using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

public class UnauthorizedException : CustomException
{
    public UnauthorizedException(string message, string? errorCode = null)
        : base(message, null, HttpStatusCode.Unauthorized, errorCode)
    {
    }
}
