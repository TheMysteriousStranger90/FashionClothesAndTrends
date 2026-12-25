using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IWishlistRepository : IGenericRepository<Wishlist>
{
    Task<Wishlist> CreateNewWishlistAsync(string userId, string wishlistName);
    Task RemoveWishlistAsync(Wishlist wishlist);
    Task<Wishlist?> GetWishlistByNameAsync(string userId, string wishlistName, CancellationToken cancellationToken);
    Task<Wishlist?> GetWishlistForUserAsync(Guid wishlistId, string userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Wishlist>> GetWishlistsByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Wishlist>> GetWishlistsByClothingItemIdAsync(Guid clothingItemId,
        CancellationToken cancellationToken);
    Task<WishlistItem> AddItemToWishlistAsync(Wishlist wishlist, Guid clothingItemId,
        CancellationToken cancellationToken);
    Task<bool> RemoveItemFromWishlistAsync(Wishlist wishlist, Guid itemId);
}
