using FashionClothesAndTrends.Application.Hubs.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FashionClothesAndTrends.WebAPI.Hubs;

/// <summary>
/// Pushes discount notifications to signed-in users. Messages are addressed with
/// <c>Clients.User(userId)</c>, which SignalR resolves from the connection's NameIdentifier claim,
/// so a client can never subscribe to another user's notifications.
/// </summary>
[Authorize]
public class DiscountNotificationHub : Hub<INotificationHub>
{
    public const string Path = "/notify";
}
