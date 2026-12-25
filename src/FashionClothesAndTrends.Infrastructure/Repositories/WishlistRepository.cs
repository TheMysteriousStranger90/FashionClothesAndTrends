using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class WishlistRepository : GenericRepository<Wishlist>, IWishlistRepository
{
    public WishlistRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Wishlist> CreateNewWishlistAsync(string userId, string wishlistName)
    {
        var wishlist = new Wishlist
        {
            UserId = userId,
            Name = wishlistName,
            Items = [],
            CreatedAt = DateTime.UtcNow,
        };

        Context.Wishlists.Add(wishlist);
        return Task.FromResult(wishlist);
    }

    public Task RemoveWishlistAsync(Wishlist wishlist)
    {
        Context.Wishlists.Remove(wishlist);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Wishlist>> GetWishlistsByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        return await Context.Wishlists
            .Where(w => w.UserId == userId)
            .Include(u => u.User)
            .Include(w => w.Items)
            .ThenInclude(i => i.ClothingItem)
            .ThenInclude(ci => ci.ClothingItemPhotos)
            .ToListAsync(cancellationToken);
    }

    public async Task<Wishlist?> GetWishlistByNameAsync(string userId, string wishlistName,
        CancellationToken cancellationToken)
    {
        return await Context.Wishlists
            .Include(w => w.Items)
            .Include(u => u.User)
            .FirstOrDefaultAsync(w => w.UserId == userId && w.Name == wishlistName, cancellationToken);
    }

    public async Task<IReadOnlyList<Wishlist>> GetWishlistsByClothingItemIdAsync(Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return await Context.Wishlists
            .Where(w => w.Items.Any(i => i.ClothingItemId == clothingItemId))
            .Include(w => w.Items)
            .Include(u => u.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<WishlistItem> AddItemToWishlistAsync(Wishlist wishlist, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        var wishlistItem = new WishlistItem
        {
            WishlistId = wishlist.Id,
            ClothingItemId = clothingItemId
        };

        wishlist.Items.Add(wishlistItem);

        await Context.Entry(wishlistItem)
            .Reference(wi => wi.ClothingItem)
            .Query()
            .Include(ci => ci.ClothingItemPhotos)
            .LoadAsync(cancellationToken);

        return wishlistItem;
    }

    public Task<bool> RemoveItemFromWishlistAsync(Wishlist wishlist, Guid itemId)
    {
        var item = wishlist.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
        {
            return Task.FromResult(false);
        }

        wishlist.Items.Remove(item);
        return Task.FromResult(true);
    }

    // The owner is part of the lookup, so another user's wishlist looks exactly like a missing one.
    public async Task<Wishlist?> GetWishlistForUserAsync(Guid wishlistId, string userId,
        CancellationToken cancellationToken)
    {
        return await Context.Wishlists
            .Include(w => w.Items)
            .ThenInclude(i => i.ClothingItem)
            .ThenInclude(ci => ci.ClothingItemPhotos)
            .FirstOrDefaultAsync(w => w.Id == wishlistId && w.UserId == userId, cancellationToken);
    }

    public override async Task<Wishlist?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await Context.Wishlists
            .Include(w => w.Items)
            .ThenInclude(i => i.ClothingItem)
            .ThenInclude(ci => ci.ClothingItemPhotos)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }
}
