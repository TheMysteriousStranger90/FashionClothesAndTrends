using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Hubs.Interfaces;

public interface INotificationHub
{
    // A DTO, never the entity: the entity drags the whole User along and cannot be serialized.
    public Task SendMessage(NotificationDto notification);
}
