using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IDiscountNotificationSender
{
    Task SendDiscountNotificationAsync(string userId, NotificationDto notification);
}
