using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IFavoriteItemRepository : IGenericRepository<FavoriteItem>
{
    Task<IEnumerable<FavoriteItem>> GetFavoritesByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<bool> IsFavoriteAsync(Guid clothingItemId, string userId, CancellationToken cancellationToken);
    Task<FavoriteItem?> GetByClothingItemIdAndUserIdAsync(Guid clothingItemId, string userId,
        CancellationToken cancellationToken);
}
