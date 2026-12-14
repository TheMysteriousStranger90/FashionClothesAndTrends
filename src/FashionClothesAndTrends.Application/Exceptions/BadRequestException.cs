using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

public class BadRequestException : CustomException
{
    public BadRequestException(string message, string? errorCode = null)
        : base(message, null, HttpStatusCode.BadRequest, errorCode)
    {
    }
}
