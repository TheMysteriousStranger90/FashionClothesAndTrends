using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

public class ForbiddenException : CustomException
{
    public ForbiddenException(string message, string? errorCode = null)
        : base(message, null, HttpStatusCode.Forbidden, errorCode)
    {
    }
}
