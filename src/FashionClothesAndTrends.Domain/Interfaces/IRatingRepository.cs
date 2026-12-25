using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IRatingRepository : IGenericRepository<Rating>
{
    Task<IEnumerable<Rating>> GetRatingsByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<IEnumerable<Rating>> GetRatingsByClothingItemIdAsync(Guid clothingItemId, CancellationToken cancellationToken);
    Task<double?> GetAverageRatingByClothingItemIdAsync(Guid clothingItemId, CancellationToken cancellationToken);
    Task AddRatingToClothingItemAsync(Rating rating, CancellationToken cancellationToken);
    Task UpdateRatingAsync(string userId, Guid clothingItemId, int value, CancellationToken cancellationToken);
    Task<Rating?> GetUserRatingAsync(string userId, Guid clothingItemId, CancellationToken cancellationToken);
}
