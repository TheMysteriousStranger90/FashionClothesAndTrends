using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IOrderHistoryService
{
    Task CreateOrderHistoryAsync(OrderHistoryDto orderHistoryDto, string userId);
    Task<IReadOnlyList<OrderHistoryToReturnDto>> GetOrderHistoriesByUserIdAsync(string userId);
    Task<OrderHistoryToReturnDto> GetOrderHistoryByIdAsync(Guid id, string userId);
    Task<IReadOnlyList<OrderHistoryToReturnDto>> GatAllOrderHistoriesAsync();
}
