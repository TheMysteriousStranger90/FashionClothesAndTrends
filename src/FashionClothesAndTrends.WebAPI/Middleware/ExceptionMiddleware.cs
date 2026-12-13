using System.Net;
using System.Text.Json;
using FashionClothesAndTrends.WebAPI.Errors;
using FashionClothesAndTrends.WebAPI.Logging;

namespace FashionClothesAndTrends.WebAPI.Middleware;

public class ExceptionMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _env = env;
        _logger = logger;
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.UnhandledException(ex);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = _env.IsDevelopment()
                ? new ApiErrorResponse((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace ?? string.Empty)
                : new ApiErrorResponse((int)HttpStatusCode.InternalServerError);

            var json = JsonSerializer.Serialize(response, SerializerOptions);

            await context.Response.WriteAsync(json);
        }
    }
}
