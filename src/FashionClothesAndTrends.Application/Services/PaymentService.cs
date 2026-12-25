using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Common;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Domain.Specifications;
using Stripe;

namespace FashionClothesAndTrends.Application.Services;

public class PaymentService : IPaymentService
{
    private const string Currency = "usd";

    private readonly IUnitOfWork _unitOfWork;
    private readonly IBasketService _basketService;
    private readonly PaymentIntentService _paymentIntents;

    public PaymentService(IUnitOfWork unitOfWork, IBasketService basketService, IStripeClient stripeClient)
    {
        _unitOfWork = unitOfWork;
        _basketService = basketService;
        // A per-client service instead of the global StripeConfiguration.ApiKey: no shared mutable state.
        _paymentIntents = new PaymentIntentService(stripeClient);
    }

    public async Task<CustomerBasket> CreateOrUpdatePaymentIntent(string basketId, string userId,
        CancellationToken cancellationToken)
    {
        var basket = await _basketService.GetBasketAsync(userId, basketId, cancellationToken)
                     ?? throw new NotFoundException("No basket found.");

        var shippingPrice = 0m;
        if (basket.DeliveryMethodId.HasValue)
        {
            var deliveryMethod = await _unitOfWork.GenericRepository<DeliveryMethod>()
                                     .GetByIdAsync(basket.DeliveryMethodId.Value, cancellationToken)
                                 ?? throw new NotFoundException("The selected delivery method no longer exists.");
            shippingPrice = deliveryMethod.Price;
        }

        // Re-price every line from the catalogue: the client's prices are only for display.
        var products = await BasketProducts.LoadAsync(_unitOfWork, basket.Items, cancellationToken);
        foreach (var item in basket.Items)
        {
            var product = products[item.Id];
            item.Price = product.Price;
            item.Discount = product.Discount;
        }

        basket.ShippingPrice = shippingPrice;

        // Must equal Order.GetTotal() for the order created from this basket.
        var amount = Money.ToMinorUnits(BasketProducts.Subtotal(basket.Items, products) + shippingPrice);

        if (string.IsNullOrEmpty(basket.PaymentIntentId))
        {
            var intent = await _paymentIntents.CreateAsync(new PaymentIntentCreateOptions
            {
                Amount = amount,
                Currency = Currency,
                AllowedPaymentMethodTypes = ["card"]
            }, cancellationToken: cancellationToken);
            basket.PaymentIntentId = intent.Id;
            basket.ClientSecret = intent.ClientSecret;
        }
        else
        {
            await _paymentIntents.UpdateAsync(basket.PaymentIntentId,
                new PaymentIntentUpdateOptions { Amount = amount }, cancellationToken: cancellationToken);
        }

        // Stripe already holds the new intent or amount. Losing its id here would leave the basket out of step,
        // so this save ignores a client that has gone away.
        return await _basketService.UpdateBasketAsync(userId, basket, CancellationToken.None)
               ?? throw new InternalServerException("Failed to save the basket.");
    }

    public Task<Order> UpdateOrderPaymentFailed(string paymentIntentId, CancellationToken cancellationToken) =>
        // A late "failed" event must not undo a payment that already succeeded.
        SetStatusAsync(paymentIntentId, OrderStatus.PaymentFailed, onlyFrom: OrderStatus.Pending, cancellationToken);

    public Task<Order> UpdateOrderPaymentSucceeded(string paymentIntentId, CancellationToken cancellationToken) =>
        SetStatusAsync(paymentIntentId, OrderStatus.PaymentReceived, onlyFrom: null, cancellationToken);

    // Stripe retries webhooks and may deliver them out of order, so a status change is applied
    // only when it is still meaningful; replays are no-ops that still answer 200.
    private async Task<Order> SetStatusAsync(string paymentIntentId, OrderStatus status, OrderStatus? onlyFrom,
        CancellationToken cancellationToken)
    {
        var spec = new OrderByPaymentIntentIdSpecification(paymentIntentId);
        var order = await _unitOfWork.GenericRepository<Order>().GetEntityWithSpec(spec, cancellationToken)
                    ?? throw new NotFoundException("No order found.");

        if (order.Status == status || (onlyFrom.HasValue && order.Status != onlyFrom.Value))
        {
            return order;
        }

        order.Status = status;
        await _unitOfWork.SaveAsync(cancellationToken);

        return order;
    }
}
