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
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotificationsByUserId()
    {
        return Ok(await _notificationService.GetNotificationsByUserIdAsync(User.GetUserId()));
    }

    [HttpGet("user/notifications/unread")]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetUnreadNotificationsByUserId()
    {
        return Ok(await _notificationService.GetUnreadNotificationsByUserIdAsync(User.GetUserId()));
    }

    [HttpPost("mark-as-read")]
    public async Task<ActionResult> MarkNotificationAsRead([FromBody] Guid notificationId)
    {
        await _notificationService.MarkNotificationAsReadAsync(User.GetUserId(), notificationId);
        return Ok();
    }
}
