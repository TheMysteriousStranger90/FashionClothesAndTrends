using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

public class InternalServerException : CustomException
{
    public InternalServerException(string message, IReadOnlyList<string>? errors = default, string? errorCode = null)
        : base(message, errors, HttpStatusCode.InternalServerError, errorCode)
    {
    }
}
