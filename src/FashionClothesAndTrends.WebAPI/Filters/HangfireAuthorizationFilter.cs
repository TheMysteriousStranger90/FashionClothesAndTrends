using FashionClothesAndTrends.WebAPI.Logging;
using Hangfire.Dashboard;

namespace FashionClothesAndTrends.WebAPI.Filters;

/// <summary>Lets only administrators open the Hangfire dashboard.</summary>
public sealed class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly ILogger<HangfireAuthorizationFilter> _logger;

    public HangfireAuthorizationFilter(ILogger<HangfireAuthorizationFilter> logger)
    {
        _logger = logger;
    }

    public bool Authorize(DashboardContext context)
    {
        // The dashboard hands over the request's own HttpContext, so no accessor or DI scope is needed.
        var httpContext = context.GetHttpContext();

        if (httpContext.User.Identity is not { IsAuthenticated: true })
        {
            _logger.HangfireUnauthenticated();
            return false;
        }

        if (!httpContext.User.IsInRole("Administrator"))
        {
            _logger.HangfireNotAdministrator();
            return false;
        }

        _logger.HangfireAccessGranted();
        return true;
    }
}
