using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface INotificationService
{
    Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken);
    Task<IEnumerable<NotificationDto>> GetNotificationsByUserIdAsync(string userId,
        CancellationToken cancellationToken);
    Task<IEnumerable<NotificationDto>> GetUnreadNotificationsByUserIdAsync(string userId,
        CancellationToken cancellationToken);
    Task MarkNotificationAsReadAsync(string userId, Guid notificationId, CancellationToken cancellationToken);
}
