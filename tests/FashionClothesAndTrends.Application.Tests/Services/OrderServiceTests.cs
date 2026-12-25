using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Domain.Specifications.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace FashionClothesAndTrends.Application.Tests.Services;

public class OrderServiceTests
{
    private const string Email = "buyer@example.com";

    private readonly Mock<IUnitOfWork> _unitOfWork = new() { DefaultValue = DefaultValue.Mock };
    private readonly Mock<IBasketService> _basketService = new();
    private readonly Mock<IOrderHistoryService> _orderHistory = new();
    private readonly DeliveryMethod _delivery = new()
    {
        Id = Guid.NewGuid(),
        ShortName = "UPS",
        DeliveryTime = "2d",
        Description = "Fast",
        Price = 5.99m
    };
    private readonly ClothingItem _coat = new()
    {
        Id = Guid.NewGuid(),
        Name = "Coat",
        Description = "Warm",
        Price = 100m,
        Discount = 25m,
        ClothingItemPhotos = [new ClothingItemPhoto { Url = "https://img/coat.jpg", PublicId = "coat", IsMain = true }]
    };
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        var userManager = new Mock<UserManager<User>>(Mock.Of<IUserStore<User>>(),
            null!, null!, null!, null!, null!, null!, null!, null!);
        userManager.Setup(m => m.FindByEmailAsync(Email)).ReturnsAsync(new User
        {
            Id = "user-1",
            Email = Email,
            FirstName = "B",
            LastName = "Uyer",
            Gender = "f",
            DateOfBirth = new DateOnly(1990, 1, 1)
        });
        _unitOfWork.Setup(u => u.UserManager).Returns(userManager.Object);
        _unitOfWork.Setup(u => u.ClothingItemRepository.GetClothingItemsByIdsAsync(It.IsAny<IReadOnlyCollection<Guid>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync([_coat]);
        _unitOfWork.Setup(u => u.GenericRepository<DeliveryMethod>().GetByIdAsync(_delivery.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(_delivery);
        _unitOfWork.Setup(u => u.SaveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _sut = new OrderService(_basketService.Object, _unitOfWork.Object, _orderHistory.Object, Mock.Of<IMapper>());
    }

    private void GivenBasket(Guid? deliveryMethodId, string? paymentIntentId = "pi_1") =>
        _basketService.Setup(b => b.GetBasketAsync("user-1", "b1",
            It.IsAny<CancellationToken>())).ReturnsAsync(new CustomerBasket("b1")
        {
            DeliveryMethodId = deliveryMethodId,
            PaymentIntentId = paymentIntentId,
            Items = [new BasketItem { Id = _coat.Id, Price = 1m, Quantity = 2 }]
        });

    private void GivenExistingOrder(Order? order) =>
        _unitOfWork.Setup(u => u.GenericRepository<Order>().GetEntityWithSpec(It.IsAny<ISpecification<Order>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

    [Fact]
    public async Task CreateOrderAsync_UsesCatalogueDiscountedPricesAndMatchesTheCharge()
    {
        GivenBasket(_delivery.Id);
        GivenExistingOrder(null);

        var order = await _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(),
            CancellationToken.None);

        order.OrderItems.Should().ContainSingle().Which.Price.Should().Be(75m);
        order.Subtotal.Should().Be(150m);
        order.GetTotal().Should().Be(155.99m); // the same total PaymentService charges for this basket
        order.OrderItems[0].ItemOrdered.MainPictureUrl.Should().Be("https://img/coat.jpg");
        _orderHistory.Verify(h => h.CreateOrderHistoryAsync(
            It.Is<OrderHistoryDto>(entry => entry.OrderId == order.Id), "user-1", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_WhenDeliveryDiffersFromThePricedBasket_ThrowsConflict()
    {
        GivenBasket(deliveryMethodId: Guid.NewGuid());

        var act = () => _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(),
            CancellationToken.None);

        (await act.Should().ThrowAsync<ConflictException>()).Which.ErrorCode.Should().Be("orders.delivery-mismatch");
    }

    [Fact]
    public async Task CreateOrderAsync_WithoutPaymentIntent_ThrowsBadRequest()
    {
        GivenBasket(_delivery.Id, paymentIntentId: null);

        var act = () => _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(),
            CancellationToken.None);

        (await act.Should().ThrowAsync<BadRequestException>()).Which.ErrorCode.Should().Be("orders.payment-intent-missing");
    }

    [Fact]
    public async Task CreateOrderAsync_WhenResubmittingAPendingOrder_UpdatesItWithoutANewHistoryEntry()
    {
        GivenBasket(_delivery.Id);
        var existing = new Order { Status = OrderStatus.Pending, PaymentIntentId = "pi_1" };
        GivenExistingOrder(existing);

        var order = await _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(),
            CancellationToken.None);

        order.Should().BeSameAs(existing);
        order.Subtotal.Should().Be(150m);
        _orderHistory.Verify(h => h.CreateOrderHistoryAsync(It.IsAny<OrderHistoryDto>(), It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_WhenTheOrderIsAlreadyPaid_ThrowsConflict()
    {
        GivenBasket(_delivery.Id);
        GivenExistingOrder(new Order { Status = OrderStatus.PaymentReceived, PaymentIntentId = "pi_1" });

        var act = () => _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(),
            CancellationToken.None);

        (await act.Should().ThrowAsync<ConflictException>()).Which.ErrorCode.Should().Be("orders.already-paid");
    }

    [Fact]
    public async Task CreateOrderAsync_AfterADeclinedCard_LetsTheBuyerTryAgain()
    {
        GivenBasket(_delivery.Id);
        GivenExistingOrder(new Order { Status = OrderStatus.PaymentFailed, PaymentIntentId = "pi_1" });

        var order = await _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(),
            CancellationToken.None);

        order.Status.Should().Be(OrderStatus.Pending);
        order.Subtotal.Should().Be(150m);
    }

    [Fact]
    public async Task CreateOrderAsync_WhenCancelledAfterSave_StillWritesHistory()
    {
        using var request = new CancellationTokenSource();
        GivenBasket(_delivery.Id);
        GivenExistingOrder(null);
        _unitOfWork.Setup(u => u.SaveAsync(request.Token)).Callback(request.Cancel).ReturnsAsync(1);

        await _sut.CreateOrderAsync(Email, _delivery.Id, "b1", new AddressAggregate(), request.Token);

        _orderHistory.Verify(h => h.CreateOrderHistoryAsync(It.IsAny<OrderHistoryDto>(), "user-1",
            It.Is<CancellationToken>(token => !token.IsCancellationRequested)), Times.Once);
    }

    [Fact]
    public async Task EditUserOrderAsync_ChangingTheDeliveryOfAPaidOrder_ThrowsConflictAndSavesNothing()
    {
        var order = GivenOrderToEdit(OrderStatus.PaymentReceived);
        var other = GivenAnotherDelivery();

        var act = () => _sut.EditUserOrderAsync(Guid.NewGuid(),
            new OrderUpdateDto { DeliveryMethodId = other.Id }, CancellationToken.None);

        (await act.Should().ThrowAsync<ConflictException>()).Which.ErrorCode.Should().Be("orders.delivery-locked");
        order.DeliveryMethod.Should().Be(_delivery);
        _unitOfWork.Verify(u => u.SaveAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EditUserOrderAsync_ChangingOnlyTheAddressOfAPaidOrder_Saves(bool sendsTheSameDelivery)
    {
        var order = GivenOrderToEdit(OrderStatus.PaymentReceived);

        await _sut.EditUserOrderAsync(Guid.NewGuid(),
            new OrderUpdateDto { DeliveryMethodId = sendsTheSameDelivery ? _delivery.Id : null },
            CancellationToken.None);

        order.DeliveryMethod.Should().Be(_delivery);
        _unitOfWork.Verify(u => u.SaveAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.PaymentFailed)]
    public async Task EditUserOrderAsync_BeforePayment_ChangesTheDelivery(OrderStatus status)
    {
        var order = GivenOrderToEdit(status);
        var other = GivenAnotherDelivery();

        await _sut.EditUserOrderAsync(Guid.NewGuid(), new OrderUpdateDto { DeliveryMethodId = other.Id },
            CancellationToken.None);

        order.DeliveryMethod.Should().Be(other);
    }

    private Order GivenOrderToEdit(OrderStatus status)
    {
        var order = new Order { Status = status, DeliveryMethod = _delivery };
        GivenExistingOrder(order);
        return order;
    }

    private DeliveryMethod GivenAnotherDelivery()
    {
        var other = new DeliveryMethod
        {
            Id = Guid.NewGuid(),
            ShortName = "FREE",
            DeliveryTime = "2w",
            Description = "Slow",
            Price = 0m
        };
        _unitOfWork.Setup(u => u.GenericRepository<DeliveryMethod>().GetByIdAsync(other.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(other);
        return other;
    }
}
