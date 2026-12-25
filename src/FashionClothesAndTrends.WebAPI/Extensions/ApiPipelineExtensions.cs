using FashionClothesAndTrends.WebAPI.Security;
using Hangfire;

namespace FashionClothesAndTrends.WebAPI.Extensions;

public static class ApiPipelineExtensions
{
    public static WebApplication UseConfiguredSecurityHeaders(
        this WebApplication app,
        IConfiguration configuration)
    {
        var csp = configuration["SecurityHeaders:ContentSecurityPolicy"]
                  ??
                  "default-src 'self'; frame-ancestors 'none'; object-src 'none'; base-uri 'self'; form-action 'self'";
        var referrerPolicy = configuration["SecurityHeaders:ReferrerPolicy"]
                             ?? "strict-origin-when-cross-origin";
        var permissionsPolicy = configuration["SecurityHeaders:PermissionsPolicy"]
                                ??
                                "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";

        // Hangfire's pages set state colours and a blank icon inline. Scripts stay limited to the API's own files.
        var dashboardCsp = $"{csp}; style-src 'self' 'unsafe-inline'; img-src 'self' data:";

        app.Use(async (context, next) =>
        {
            var isDashboard = context.Request.Path.StartsWithSegments(HangfireDashboardAuth.Path);

            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["Referrer-Policy"] = referrerPolicy;
            context.Response.Headers["Permissions-Policy"] = permissionsPolicy;
            context.Response.Headers["Content-Security-Policy"] = isDashboard ? dashboardCsp : csp;
            context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";
            context.Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";

            await next();
        });

        return app;
    }

    public static WebApplication UseConfiguredHttpsRedirection(this WebApplication app)
    {
        // Health probes and Prometheus reach the container directly over HTTP inside the private network.
        app.UseWhen(context => !IsInternalProbe(context.Request.Path), branch => branch.UseHttpsRedirection());

        return app;
    }

    private static bool IsInternalProbe(PathString path) =>
        path.StartsWithSegments("/health") || path.StartsWithSegments("/metrics");

    public static WebApplication MapConfiguredHangfireDashboard(this WebApplication app)
    {
        app.MapHangfireDashboardWithAuthorizationPolicy(HangfireDashboardAuth.Policy, HangfireDashboardAuth.Path,
                new DashboardOptions
                {
                    AppPath = GetAdminPanelUrl(app.Configuration, app.Environment),
                    DisplayStorageConnectionString = false
                })
            // The page polls its statistics every two seconds and would eat the caller's API allowance.
            .DisableRateLimiting();

        return app;
    }

    // "Back to site": in production the client shares the dashboard's origin, in development it has its own.
    private static string GetAdminPanelUrl(IConfiguration configuration, IHostEnvironment environment)
    {
        var clientOrigin = environment.IsDevelopment()
            ? configuration["Cors:AllowedOrigins:0"]
            : null;

        return configuration["Hangfire:BackUrl"] ?? $"{clientOrigin}/admin";
    }

    public static WebApplication UseConfiguredRequestPipeline(
        this WebApplication app,
        IConfiguration configuration)
    {
        app.UseRouting();
        app.UseCors(ApiInfrastructureExtensions.FrontendCorsPolicy);
        app.UseResponseCaching();
        app.UseConfiguredSecurityHeaders(configuration);
        // Authentication runs before the rate limiter so limits can be partitioned per user.
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();

        return app;
    }
}
