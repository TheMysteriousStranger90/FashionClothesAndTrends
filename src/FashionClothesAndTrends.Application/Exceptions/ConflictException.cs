using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

public class ConflictException : CustomException
{
    public ConflictException(string message, string? errorCode = null)
        : base(message, null, HttpStatusCode.Conflict, errorCode)
    {
    }
}
