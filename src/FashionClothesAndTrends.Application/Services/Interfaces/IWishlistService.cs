using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IWishlistService
{
    Task<IReadOnlyList<WishlistDto>> GetWishlistsByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<WishlistDto?> GetWishlistByNameAsync(string userId, string name, CancellationToken cancellationToken);
    Task<WishlistDto> CreateWishlistAsync(string userId, string name, CancellationToken cancellationToken);
    Task<bool> DeleteWishlistAsync(Guid wishlistId, string userId, CancellationToken cancellationToken);
    Task<WishlistItemDto> AddItemToWishlistAsync(string userId, Guid clothingItemId, Guid? wishlistId,
        CancellationToken cancellationToken);
    Task<bool> RemoveItemFromWishlistAsync(Guid wishlistId, Guid itemId, string userId,
        CancellationToken cancellationToken);
}
