using FashionClothesAndTrends.WebAPI.Logging;
using Hangfire.Dashboard;

namespace FashionClothesAndTrends.WebAPI.Filters;

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly ILogger<HangfireAuthorizationFilter> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HangfireAuthorizationFilter(ILogger<HangfireAuthorizationFilter> logger,
        IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public bool Authorize(DashboardContext context)
    {
        HttpContext? httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null)
        {
            _logger.HangfireNoHttpContext();
            return false;
        }

        if (httpContext.User.Identity == null || !httpContext.User.Identity.IsAuthenticated)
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
