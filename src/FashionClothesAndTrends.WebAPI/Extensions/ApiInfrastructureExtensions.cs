using System.Diagnostics;
using System.Globalization;
using System.Threading.RateLimiting;
using Asp.Versioning;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.WebAPI.Errors;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;

namespace FashionClothesAndTrends.WebAPI.Extensions;

public static class ApiInfrastructureExtensions
{
    public const string FrontendCorsPolicy = "FrontendCorsPolicy";

    public static IServiceCollection AddApiInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddConfiguredForwardedHeaders(configuration);
        services.AddConfiguredHsts();
        services.AddConfiguredProblemDetails();
        services.AddHttpContextAccessor();

        services.AddConfiguredCors(configuration, environment);
        services.AddConfiguredRateLimiting(configuration);
        services.AddConfiguredResponseCompression();
        services.AddConfiguredApiVersioning();
        services.AddConfiguredHangfire(configuration);
        services.AddResponseCaching();

        return services;
    }

    public static IServiceCollection AddConfiguredForwardedHeaders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var knownNetworks = (configuration.GetSection("ForwardedHeaders:KnownNetworks").Get<string[]>() ?? [])
            .Where(network => !string.IsNullOrWhiteSpace(network))
            .Select(System.Net.IPNetwork.Parse)
            .ToArray();

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            // One hop: nginx. Entries a client adds to the chain itself are never read.
            options.ForwardLimit = 1;

            // Nothing configured keeps the default, which trusts loopback only.
            if (knownNetworks.Length == 0)
            {
                return;
            }

            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();
            foreach (var network in knownNetworks)
            {
                options.KnownIPNetworks.Add(network);
            }
        });

        return services;
    }

    public static IServiceCollection AddConfiguredHsts(this IServiceCollection services)
    {
        // No "preload": joining the browsers' built-in list is hard to undo and is the domain owner's call.
        services.AddHsts(options =>
        {
            options.MaxAge = TimeSpan.FromDays(365);
            options.IncludeSubDomains = true;
        });

        return services;
    }

    public static IServiceCollection AddConfiguredProblemDetails(this IServiceCollection services)
    {
        // Every error body is RFC 9457 ProblemDetails with a stable "code" and the "traceId"
        // that ties it to the server logs; [ApiController] validation and empty 4xx/5xx
        // responses (via UseStatusCodePages) pass through the same customization.
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var problem = context.ProblemDetails;
            var isValidation = problem is ValidationProblemDetails or HttpValidationProblemDetails;

            problem.Extensions.TryAdd("code",
                isValidation ? ErrorCodes.ValidationFailed : ErrorCodes.ForStatus(problem.Status ?? 500));
            problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
            problem.Instance ??= context.HttpContext.Request.Path;
        });
        services.AddExceptionHandler<ApplicationExceptionHandler>();

        return services;
    }

    public static IServiceCollection AddConfiguredCors(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var configuredOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                                ?? Array.Empty<string>();

        var allowedOrigins = configuredOrigins
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (!environment.IsDevelopment() && allowedOrigins.Length == 0)
        {
            throw new InvalidOperationException(
                "Cors:AllowedOrigins must be configured for non-development environments.");
        }

        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicy, policy =>
            {
                var origins = allowedOrigins.Length > 0
                    ? allowedOrigins
                    : ["https://localhost:4200"];

                policy.WithOrigins(origins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials()
                    .WithExposedHeaders("WWW-Authenticate");
            });
        });

        return services;
    }

    public static IServiceCollection AddConfiguredRateLimiting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var globalPermitLimit = configuration.GetValue<int?>("RateLimiting:Global:PermitLimit") ?? 100;
        var globalWindowSeconds = configuration.GetValue<int?>("RateLimiting:Global:WindowSeconds") ?? 60;

        var authPermitLimit = configuration.GetValue<int?>("RateLimiting:Authentication:PermitLimit") ?? 5;
        var authWindowMinutes = configuration.GetValue<int?>("RateLimiting:Authentication:WindowMinutes") ?? 5;

        var registrationPermitLimit = configuration.GetValue<int?>("RateLimiting:Registration:PermitLimit") ?? 3;
        var registrationWindowMinutes = configuration.GetValue<int?>("RateLimiting:Registration:WindowMinutes") ?? 60;

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // Tell clients when to retry; the empty 429 body becomes ProblemDetails via UseStatusCodePages.
            options.OnRejected = (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.User.Identity?.Name is { Length: > 0 } userName
                        ? $"user:{userName}"
                        : $"ip:{context.Connection.RemoteIpAddress}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = globalPermitLimit,
                        Window = TimeSpan.FromSeconds(globalWindowSeconds)
                    }));

            options.AddPolicy("authentication", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = authPermitLimit,
                        Window = TimeSpan.FromMinutes(authWindowMinutes)
                    }));

            options.AddPolicy("registration", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = registrationPermitLimit,
                        Window = TimeSpan.FromMinutes(registrationWindowMinutes)
                    }));
        });

        return services;
    }

    public static IServiceCollection AddConfiguredResponseCompression(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        return services;
    }

    public static IServiceCollection AddConfiguredApiVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = new QueryStringApiVersionReader();
        })
            // Without AddMvc() the [ApiVersion] attributes on controllers are ignored.
            .AddMvc()
            // Group name "v1" matches the Swagger document registered in SwaggerServiceExtensions.
            .AddApiExplorer(options => options.GroupNameFormat = "'v'VVV");

        return services;
    }

    public static IServiceCollection AddConfiguredHangfire(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var sqlConnectionString = configuration.GetRequiredSqlConnectionString();

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(sqlConnectionString));

        services.AddHangfireServer();
        // The dashboard checks an antiforgery token on its commands only when this service is registered.
        services.AddAntiforgery();

        return services;
    }
}
