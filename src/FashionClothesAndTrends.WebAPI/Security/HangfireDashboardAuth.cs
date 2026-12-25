namespace FashionClothesAndTrends.WebAPI.Security;

/// <summary>
/// The Hangfire dashboard is opened by browser navigation, which cannot carry the API's bearer token.
/// An administrator exchanges the token for a short-lived cookie that is sent to the dashboard only.
/// </summary>
public static class HangfireDashboardAuth
{
    public const string Scheme = "HangfireDashboard";
    public const string Policy = "HangfireDashboard";
    public const string Path = "/jobs";
    public const string CookieName = "__Secure-fct-jobs";

    public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(1);
}
