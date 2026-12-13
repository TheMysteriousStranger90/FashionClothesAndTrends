using System.Security.Claims;
using FashionClothesAndTrends.Application.Exceptions;

namespace FashionClothesAndTrends.WebAPI.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string? GetUserName(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Name)?.Value;
    }

    public static string GetRequiredUserName(this ClaimsPrincipal user)
    {
        return user.GetUserName() is { Length: > 0 } userName
            ? userName
            : throw new UnauthorizedException("The access token has no user name claim.");
    }

    public static string GetUserId(this ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? throw new UnauthorizedException("The access token has no user identifier claim.");
    }

    public static string? GetUserEmail(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Email);
    }
}
