using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Infrastructure.Context;
using FashionClothesAndTrends.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Tests.Repositories;

/// <summary>User A's rows must look missing to user B, so ids can't be probed across accounts.</summary>
public class OwnerScopedQueryTests : IDisposable
{
    private const string Alice = "alice";
    private const string Bob = "bob";

    private readonly ApplicationDbContext _context;

    public OwnerScopedQueryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetWishlistForUserAsync_WhenCallerOwnsIt_ReturnsTheWishlist()
    {
        var wishlist = await SeedWishlistAsync(Alice);

        var result = await new WishlistRepository(_context).GetWishlistForUserAsync(wishlist.Id, Alice,
            CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(wishlist.Id);
    }

    [Fact]
    public async Task GetWishlistForUserAsync_WhenItBelongsToAnotherUser_ReturnsNull()
    {
        var wishlist = await SeedWishlistAsync(Alice);

        var result = await new WishlistRepository(_context).GetWishlistForUserAsync(wishlist.Id, Bob,
            CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetOrderHistoryForUserAsync_WhenItBelongsToAnotherUser_ReturnsNull()
    {
        var history = new OrderHistory
        {
            UserId = Alice,
            ShippingAddress = "1 Main St",
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 10m
        };
        _context.OrderHistories.Add(history);
        await _context.SaveChangesAsync();
        var repository = new OrderHistoryRepository(_context);

        var forOwner = await repository.GetOrderHistoryForUserAsync(history.Id, Alice, CancellationToken.None);
        var forOther = await repository.GetOrderHistoryForUserAsync(history.Id, Bob, CancellationToken.None);

        forOwner.Should().NotBeNull();
        forOther.Should().BeNull();
    }

    private async Task<Wishlist> SeedWishlistAsync(string userId)
    {
        var wishlist = new Wishlist { UserId = userId, Name = "Summer" };
        _context.Wishlists.Add(wishlist);
        await _context.SaveChangesAsync();
        return wishlist;
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
