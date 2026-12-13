using FashionClothesAndTrends.Domain.Entities.OrderAggregate;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IOrderHistoryRepository : IGenericRepository<OrderHistory>
{
    Task<IEnumerable<OrderHistory>> GetOrderHistoryByUserIdAsync(string userId);
    Task<OrderHistory?> GetOrderHistoryForUserAsync(Guid id, string userId);
}
