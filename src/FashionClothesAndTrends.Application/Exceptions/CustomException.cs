using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

/// <summary>
/// An expected failure raised by an application service. The API turns it into a ProblemDetails
/// response with <see cref="StatusCode"/>, <see cref="ErrorCode"/> and the message as <c>detail</c>,
/// so the message must be safe to show to the caller.
/// </summary>
public class CustomException : Exception
{
    public IReadOnlyList<string>? ErrorMessages { get; }

    public HttpStatusCode StatusCode { get; }

    public string ErrorCode { get; }

    public CustomException(string message, IReadOnlyList<string>? errors = default,
        HttpStatusCode statusCode = HttpStatusCode.InternalServerError, string? errorCode = null)
        : base(message)
    {
        ErrorMessages = errors;
        StatusCode = statusCode;
        ErrorCode = errorCode ?? ErrorCodes.ForStatus((int)statusCode);
    }
}
