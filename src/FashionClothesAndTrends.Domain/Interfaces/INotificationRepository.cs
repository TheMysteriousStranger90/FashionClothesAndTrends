using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<IReadOnlyList<Notification>> GetNotificationsByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Notification>> GetUnreadNotificationsByUserIdAsync(string userId,
        CancellationToken cancellationToken);
    Task AddNotificationAsync(Notification notification);
}
