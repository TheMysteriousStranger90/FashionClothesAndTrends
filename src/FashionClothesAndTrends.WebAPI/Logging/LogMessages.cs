using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.WebAPI.Logging;

// Source-generated log methods: no boxing or template parsing per call, and no PII
// (emails, names) in Information-level events.
internal static partial class LogMessages
{
    [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "User {UserId} registered")]
    public static partial void UserRegistered(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Information, Message = "User {UserId} logged in")]
    public static partial void UserLoggedIn(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Payment {PaymentIntentId} succeeded")]
    public static partial void PaymentSucceeded(this ILogger logger, string paymentIntentId);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Information, Message = "Payment {PaymentIntentId} failed")]
    public static partial void PaymentFailed(this ILogger logger, string paymentIntentId);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Information, Message = "Order {OrderId} status set to {OrderStatus}")]
    public static partial void OrderPaymentStatusUpdated(this ILogger logger, Guid orderId, OrderStatus orderStatus);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Warning, Message = "Stripe webhook was rejected")]
    public static partial void StripeWebhookRejected(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 3000, Level = LogLevel.Warning, Message = "Hangfire dashboard: no HttpContext, access denied")]
    public static partial void HangfireNoHttpContext(this ILogger logger);

    [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Hangfire dashboard: unauthenticated user, access denied")]
    public static partial void HangfireUnauthenticated(this ILogger logger);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Information, Message = "Hangfire dashboard: user is not an administrator, access denied")]
    public static partial void HangfireNotAdministrator(this ILogger logger);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Debug, Message = "Hangfire dashboard: access granted")]
    public static partial void HangfireAccessGranted(this ILogger logger);


    [LoggerMessage(EventId = 9000, Level = LogLevel.Error, Message = "Unhandled exception while processing the request")]
    public static partial void UnhandledException(this ILogger logger, Exception exception);
    [LoggerMessage(EventId = 9001, Level = LogLevel.Error, Message = "Database migration or seeding failed")]
    public static partial void DatabaseInitializationFailed(this ILogger logger, Exception exception);
}
