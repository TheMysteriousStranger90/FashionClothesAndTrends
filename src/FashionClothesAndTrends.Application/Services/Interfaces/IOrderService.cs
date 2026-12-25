using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(string buyerEmail, Guid deliveryMethodId, string basketId,
        AddressAggregate shippingAddress, CancellationToken cancellationToken);

    Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail, CancellationToken cancellationToken);
    Task<Order> GetOrderByIdAsync(Guid id, string buyerEmail, CancellationToken cancellationToken);
    Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync(CancellationToken cancellationToken);
    Task EditUserOrderAsync(Guid orderId, OrderUpdateDto orderUpdateDto, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderToReturnDto>> GetOrdersByUserEmailAsync(string buyerEmail,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken);
}
