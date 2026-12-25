using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IOrderHistoryService
{
    Task CreateOrderHistoryAsync(OrderHistoryDto orderHistoryDto, string userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderHistoryToReturnDto>> GetOrderHistoriesByUserIdAsync(string userId,
        CancellationToken cancellationToken);
    Task<OrderHistoryToReturnDto> GetOrderHistoryByIdAsync(Guid id, string userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderHistoryToReturnDto>> GatAllOrderHistoriesAsync(CancellationToken cancellationToken);
}
