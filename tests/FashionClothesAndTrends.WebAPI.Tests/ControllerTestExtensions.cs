using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Tests;

internal static class ControllerTestExtensions
{
    /// <summary>Signs the controller's request in as the given user, the way the JWT handler would.</summary>
    public static TController WithUser<TController>(this TController controller, string userId,
        string userName = "testuser", string email = "test@example.com")
        where TController : ControllerBase
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, userName),
            new Claim(ClaimTypes.Email, email)
        ], "test");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        return controller;
    }
}
