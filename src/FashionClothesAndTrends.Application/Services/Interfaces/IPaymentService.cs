using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IPaymentService
{
    Task<CustomerBasket> CreateOrUpdatePaymentIntent(string basketId, string userId,
        CancellationToken cancellationToken);
    Task<Order> UpdateOrderPaymentSucceeded(string paymentIntentId, CancellationToken cancellationToken);
    Task<Order> UpdateOrderPaymentFailed(string paymentIntentId, CancellationToken cancellationToken);
}
