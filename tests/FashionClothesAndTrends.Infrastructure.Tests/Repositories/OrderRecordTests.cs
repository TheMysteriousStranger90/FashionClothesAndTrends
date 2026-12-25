using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Domain.Specifications;
using FashionClothesAndTrends.Infrastructure.Context;
using FashionClothesAndTrends.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Tests.Repositories;

/// <summary>What a buyer sees later about an order: read back in a new context, as in a later request.</summary>
public sealed class OrderRecordTests
{
    private const string Email = "buyer@example.com";

    private readonly DbContextOptions<ApplicationDbContext> _options =
        new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

    [Fact]
    public async Task Order_ReadBackLater_StillHasTheProductPicture()
    {
        var order = await SaveOrderAsync();

        await using var context = new ApplicationDbContext(_options);
        var loaded = await new GenericRepository<Order>(context).GetEntityWithSpec(
            new OrdersWithItemsAndOrderingSpecification(order.Id, Email), CancellationToken.None);

        loaded!.OrderItems.Single().ItemOrdered.MainPictureUrl.Should().Be("https://img/main.jpg");
    }

    [Fact]
    public async Task OrderHistory_AfterThePaymentArrives_LeadsToThePaidOrder()
    {
        var order = await SaveOrderAsync();
        Guid entryId;
        await using (var context = new ApplicationDbContext(_options))
        {
            var entry = new OrderHistory
            {
                OrderId = order.Id, UserId = "user-1", ShippingAddress = "1 Main St", Status = OrderStatus.Pending,
                User = new User
                {
                    Id = "user-1", UserName = "buyer", FirstName = "B", LastName = "Uyer", Gender = "f",
                    DateOfBirth = new DateOnly(1990, 1, 1)
                }
            };
            context.OrderHistories.Add(entry);
            (await context.Orders.SingleAsync()).Status = OrderStatus.PaymentReceived;
            await context.SaveChangesAsync();
            entryId = entry.Id;
        }

        await using var later = new ApplicationDbContext(_options);
        var repository = new OrderHistoryRepository(later);

        (await repository.GetOrderHistoryByUserIdAsync("user-1", CancellationToken.None))
            .Single().Order!.Status.Should().Be(OrderStatus.PaymentReceived);
        later.ChangeTracker.Clear();
        (await repository.GetOrderHistoryForUserAsync(entryId, "user-1", CancellationToken.None))!
            .Order!.Status.Should().Be(OrderStatus.PaymentReceived);
        later.ChangeTracker.Clear();
        (await repository.ListAllAsync(CancellationToken.None)).Single().Order.Should().NotBeNull();
    }

    [Fact]
    public async Task OrderWithDeliveryMethodSpecification_LoadsATrackedOrderWithItsDelivery()
    {
        var order = await SaveOrderAsync();

        await using var context = new ApplicationDbContext(_options);
        var loaded = await new GenericRepository<Order>(context).GetEntityWithSpec(
            new OrderWithDeliveryMethodSpecification(order.Id), CancellationToken.None);

        loaded!.DeliveryMethod.ShortName.Should().Be("UPS");
        context.Entry(loaded).State.Should().Be(EntityState.Unchanged);
    }

    private async Task<Order> SaveOrderAsync()
    {
        ClothingItemPhoto[] photos =
        [
            new() { Url = "https://img/side.jpg", PublicId = "side" },
            new() { Url = "https://img/main.jpg", PublicId = "main", IsMain = true }
        ];
        var line = new OrderItem(new ClothingItemOrdered(Guid.NewGuid(), "Coat", photos), 100m, 1);
        var address = new AddressAggregate
        {
            FirstName = "B",
            LastName = "Uyer",
            AddressLine = "1 Main St",
            City = "Kyiv",
            State = "Kyiv",
            PostalCode = "01001",
            Country = "Ukraine"
        };
        var delivery = new DeliveryMethod { ShortName = "UPS", DeliveryTime = "2d", Description = "Fast", Price = 5m };
        var order = new Order([line], Email, address, delivery, 100m, "pi_1");

        await using var context = new ApplicationDbContext(_options);
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return order;
    }
}
