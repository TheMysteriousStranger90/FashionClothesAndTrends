using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Infrastructure.Context;
using FashionClothesAndTrends.Infrastructure.UoW;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FashionClothesAndTrends.Infrastructure.Tests.Repositories;

/// <summary>A buyer whose card is declined submits the same checkout again; the order is updated in place.</summary>
public sealed class OrderResubmissionTests
{
    private const string Email = "buyer@example.com";

    private readonly DbContextOptions<ApplicationDbContext> _options =
        new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
    private readonly DeliveryMethod _delivery =
        new() { Id = Guid.NewGuid(), ShortName = "UPS", DeliveryTime = "2d", Description = "Fast", Price = 5m };
    private readonly ClothingItem _coat = new()
    {
        Id = Guid.NewGuid(),
        Name = "Coat",
        Description = "Warm",
        Price = 100m,
        ClothingBrand = new ClothingBrand { Name = "Prada", Description = "Milan" }
    };
    private readonly Mock<IOrderHistoryService> _history = new();

    [Fact]
    public async Task CreateOrderAsync_SubmittedAgainAfterADecline_KeepsOneOrderWithOnlyTheNewLines()
    {
        await using (var context = new ApplicationDbContext(_options))
        {
            context.AddRange(_delivery, _coat);
            await context.SaveChangesAsync();
        }

        await SubmitAsync(1, 2);
        await using (var context = new ApplicationDbContext(_options))
        {
            (await context.Orders.SingleAsync()).Status = OrderStatus.PaymentFailed;
            await context.SaveChangesAsync();
        }

        await SubmitAsync(3);

        await using var check = new ApplicationDbContext(_options);
        var order = await check.Orders.Include(o => o.OrderItems).SingleAsync();
        order.Status.Should().Be(OrderStatus.Pending);
        order.Subtotal.Should().Be(300m);
        order.OrderItems.Should().ContainSingle().Which.Quantity.Should().Be(3);
        (await check.Set<OrderItem>().CountAsync()).Should().Be(1, "the replaced line must not stay as an orphan");
        _history.Verify(h => h.CreateOrderHistoryAsync(It.IsAny<OrderHistoryDto>(), "user-1",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // A new context per submission, as in two separate HTTP requests.
    private async Task SubmitAsync(params int[] quantities)
    {
        await using var context = new ApplicationDbContext(_options);
        var users = new Mock<UserManager<User>>(Mock.Of<IUserStore<User>>(),
            null!, null!, null!, null!, null!, null!, null!, null!);
        users.Setup(m => m.FindByEmailAsync(Email)).ReturnsAsync(new User
        {
            Id = "user-1",
            FirstName = "B",
            LastName = "Uyer",
            Gender = "f",
            DateOfBirth = new DateOnly(1990, 1, 1)
        });
        var basket = new Mock<IBasketService>();
        basket.Setup(b => b.GetBasketAsync("user-1", "b1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CustomerBasket("b1")
            {
                DeliveryMethodId = _delivery.Id,
                PaymentIntentId = "pi_1",
                Items = quantities.Select(quantity => new BasketItem { Id = _coat.Id, Quantity = quantity }).ToList()
            });
        var service = new OrderService(basket.Object, new UnitOfWork(context, users.Object, null!, null!),
            _history.Object, Mock.Of<IMapper>());

        await service.CreateOrderAsync(Email, _delivery.Id, "b1", Address(), CancellationToken.None);
    }

    private static AddressAggregate Address() => new()
    {
        FirstName = "B",
        LastName = "Uyer",
        AddressLine = "1 Main St",
        City = "Kyiv",
        State = "Kyiv",
        PostalCode = "01001",
        Country = "Ukraine"
    };
}
