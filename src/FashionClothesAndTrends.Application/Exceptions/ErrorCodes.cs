namespace FashionClothesAndTrends.Application.Exceptions;

/// <summary>
/// Stable error codes sent in the <c>code</c> extension of every ProblemDetails response.
/// Clients switch on these; the human-readable <c>detail</c> text may change.
/// Business-specific codes use <c>&lt;area&gt;.&lt;reason&gt;</c> in kebab case (for example <c>orders.payment-intent-missing</c>).
/// </summary>
public static class ErrorCodes
{
    public const string BadRequest = "bad-request";
    public const string ValidationFailed = "validation-failed";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not-found";
    public const string Conflict = "conflict";
    public const string StaleVersion = "stale-version";
    public const string TooManyRequests = "too-many-requests";
    public const string ServerError = "server-error";

    public static string ForStatus(int statusCode) => statusCode switch
    {
        400 => BadRequest,
        401 => Unauthorized,
        403 => Forbidden,
        404 => NotFound,
        409 => Conflict,
        429 => TooManyRequests,
        >= 500 => ServerError,
        _ => $"http-{statusCode}"
    };
}
