using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Domain.Specifications.Interfaces;
using FluentAssertions;
using Moq;
using Stripe;

namespace FashionClothesAndTrends.Application.Tests.Services;

public class PaymentServiceTests
{
    private const string UserId = "user-1";

    private readonly Mock<IUnitOfWork> _unitOfWork = new() { DefaultValue = DefaultValue.Mock };
    private readonly Mock<IBasketService> _basketService = new();
    private readonly Mock<IStripeClient> _stripe = new();
    private readonly List<BaseOptions> _sentToStripe = [];
    private readonly PaymentService _sut;

    public PaymentServiceTests()
    {
        // Stripe is the third-party boundary: capture what would be sent instead of calling it.
        _stripe.Setup(s => s.RequestAsync<PaymentIntent>(It.IsAny<HttpMethod>(), It.IsAny<string>(),
                It.IsAny<BaseOptions>(), It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()))
            .Callback<HttpMethod, string, BaseOptions, RequestOptions, CancellationToken>(
                (_, _, options, _, _) => _sentToStripe.Add(options))
            .ReturnsAsync(new PaymentIntent { Id = "pi_123", ClientSecret = "secret_123" });

        _basketService.Setup(b => b.UpdateBasketAsync(UserId, It.IsAny<CustomerBasket>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, CustomerBasket basket, CancellationToken _) => basket);

        _sut = new PaymentService(_unitOfWork.Object, _basketService.Object, _stripe.Object);
    }

    private void GivenCatalogue(params ClothingItem[] items) =>
        _unitOfWork.Setup(u => u.ClothingItemRepository.GetClothingItemsByIdsAsync(It.IsAny<IReadOnlyCollection<Guid>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

    private void GivenBasket(CustomerBasket basket) =>
        _basketService.Setup(b => b.GetBasketAsync(UserId, basket.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(basket);

    private static ClothingItem Product(decimal price, decimal? discount) =>
        new() { Id = Guid.NewGuid(), Name = "Coat", Description = "Warm", Price = price, Discount = discount };

    [Fact]
    public async Task CreateOrUpdatePaymentIntent_ChargesDiscountedPricesPlusShippingInCents()
    {
        // Arrange: 2 x $100 at 25% off = $150, plus $5.99 shipping = $155.99
        var coat = Product(100m, 25m);
        var delivery = new DeliveryMethod
        {
            Id = Guid.NewGuid(),
            ShortName = "UPS",
            DeliveryTime = "2d",
            Description = "Fast",
            Price = 5.99m
        };
        GivenCatalogue(coat);
        GivenBasket(new CustomerBasket("b1")
        {
            DeliveryMethodId = delivery.Id,
            // The client claims a lower price; the server must ignore it.
            Items = [new BasketItem { Id = coat.Id, Price = 1m, Quantity = 2 }]
        });
        _unitOfWork.Setup(u => u.GenericRepository<DeliveryMethod>().GetByIdAsync(delivery.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(delivery);

        // Act
        var basket = await _sut.CreateOrUpdatePaymentIntent("b1", UserId, CancellationToken.None);

        // Assert
        _sentToStripe.Should().ContainSingle()
            .Which.Should().BeOfType<PaymentIntentCreateOptions>()
            .Which.Amount.Should().Be(15599);
        basket.PaymentIntentId.Should().Be("pi_123");
        basket.Items[0].Price.Should().Be(100m);
        basket.ShippingPrice.Should().Be(5.99m);
    }

    [Fact]
    public async Task CreateOrUpdatePaymentIntent_OffersCardsOnly()
    {
        var shirt = Product(19.99m, null);
        GivenCatalogue(shirt);
        GivenBasket(new CustomerBasket("b1") { Items = [new BasketItem { Id = shirt.Id, Quantity = 1 }] });

        await _sut.CreateOrUpdatePaymentIntent("b1", UserId, CancellationToken.None);

        // The checkout page has card fields only, so no other method could be completed.
        _sentToStripe.Should().ContainSingle()
            .Which.Should().BeOfType<PaymentIntentCreateOptions>()
            .Which.AllowedPaymentMethodTypes.Should().Equal("card");
    }

    [Fact]
    public async Task CreateOrUpdatePaymentIntent_WithExistingIntent_UpdatesTheAmount()
    {
        var shirt = Product(19.99m, null);
        GivenCatalogue(shirt);
        GivenBasket(new CustomerBasket("b1")
        {
            PaymentIntentId = "pi_existing",
            Items = [new BasketItem { Id = shirt.Id, Quantity = 3 }]
        });

        await _sut.CreateOrUpdatePaymentIntent("b1", UserId, CancellationToken.None);

        _sentToStripe.Should().ContainSingle()
            .Which.Should().BeOfType<PaymentIntentUpdateOptions>()
            .Which.Amount.Should().Be(5997);
    }

    [Fact]
    public async Task UpdateOrderPaymentFailed_AfterPaymentSucceeded_KeepsTheOrderPaid()
    {
        var order = new Order { Status = OrderStatus.PaymentReceived, PaymentIntentId = "pi_1" };
        _unitOfWork.Setup(u => u.GenericRepository<Order>().GetEntityWithSpec(It.IsAny<ISpecification<Order>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _sut.UpdateOrderPaymentFailed("pi_1", CancellationToken.None);

        result.Status.Should().Be(OrderStatus.PaymentReceived);
        _unitOfWork.Verify(u => u.SaveAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateOrderPaymentSucceeded_WhenPending_MarksPaidAndSaves()
    {
        var order = new Order { Status = OrderStatus.Pending, PaymentIntentId = "pi_1" };
        _unitOfWork.Setup(u => u.GenericRepository<Order>().GetEntityWithSpec(It.IsAny<ISpecification<Order>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _sut.UpdateOrderPaymentSucceeded("pi_1", CancellationToken.None);

        result.Status.Should().Be(OrderStatus.PaymentReceived);
        _unitOfWork.Verify(u => u.SaveAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrUpdatePaymentIntent_PassesTheTokenToStripe()
    {
        using var request = new CancellationTokenSource();
        var shirt = Product(19.99m, null);
        GivenCatalogue(shirt);
        GivenBasket(new CustomerBasket("b1") { Items = [new BasketItem { Id = shirt.Id, Quantity = 1 }] });

        await _sut.CreateOrUpdatePaymentIntent("b1", UserId, request.Token);

        _stripe.Verify(s => s.RequestAsync<PaymentIntent>(It.IsAny<HttpMethod>(), It.IsAny<string>(),
            It.IsAny<BaseOptions>(), It.IsAny<RequestOptions>(), request.Token), Times.Once);
    }

    [Fact]
    public async Task CreateOrUpdatePaymentIntent_WhenCancelledAfterStripeAnswered_StillSavesTheIntentId()
    {
        using var request = new CancellationTokenSource();
        var shirt = Product(19.99m, null);
        GivenCatalogue(shirt);
        GivenBasket(new CustomerBasket("b1") { Items = [new BasketItem { Id = shirt.Id, Quantity = 1 }] });
        _stripe.Setup(s => s.RequestAsync<PaymentIntent>(It.IsAny<HttpMethod>(), It.IsAny<string>(),
                It.IsAny<BaseOptions>(), It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()))
            .Callback(request.Cancel)
            .ReturnsAsync(new PaymentIntent { Id = "pi_late", ClientSecret = "secret" });

        await _sut.CreateOrUpdatePaymentIntent("b1", UserId, request.Token);

        _basketService.Verify(b => b.UpdateBasketAsync(UserId,
            It.Is<CustomerBasket>(basket => basket.PaymentIntentId == "pi_late"),
            It.Is<CancellationToken>(token => !token.IsCancellationRequested)), Times.Once);
    }
}
