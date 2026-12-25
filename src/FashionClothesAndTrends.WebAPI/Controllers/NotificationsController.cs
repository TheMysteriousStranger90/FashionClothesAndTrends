using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class NotificationsController : BaseApiController
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet("user/notifications")]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotificationsByUserId(
        CancellationToken cancellationToken)
    {
        return Ok(await _notificationService.GetNotificationsByUserIdAsync(User.GetUserId(), cancellationToken));
    }

    [HttpGet("user/notifications/unread")]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetUnreadNotificationsByUserId(
        CancellationToken cancellationToken)
    {
        return Ok(await _notificationService.GetUnreadNotificationsByUserIdAsync(User.GetUserId(), cancellationToken));
    }

    [HttpPost("mark-as-read")]
    public async Task<ActionResult> MarkNotificationAsRead([FromBody] Guid notificationId,
        CancellationToken cancellationToken)
    {
        await _notificationService.MarkNotificationAsReadAsync(User.GetUserId(), notificationId, cancellationToken);
        return Ok();
    }
}
