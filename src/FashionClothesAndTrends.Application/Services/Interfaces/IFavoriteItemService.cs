using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IFavoriteItemService
{
    Task AddFavoriteAsync(Guid clothingItemId, string userId, CancellationToken cancellationToken);
    Task RemoveFavoriteAsync(Guid clothingItemId, string userId, CancellationToken cancellationToken);
    Task<IEnumerable<FavoriteItemDto>> GetFavoritesByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<bool> IsFavoriteAsync(Guid clothingItemId, string userId, CancellationToken cancellationToken);
}
