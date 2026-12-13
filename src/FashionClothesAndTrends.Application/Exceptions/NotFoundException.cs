using System.Net;

namespace FashionClothesAndTrends.Application.Exceptions;

public class NotFoundException : CustomException
{
    public NotFoundException(string message, string? errorCode = null)
        : base(message, null, HttpStatusCode.NotFound, errorCode)
    {
    }
}
