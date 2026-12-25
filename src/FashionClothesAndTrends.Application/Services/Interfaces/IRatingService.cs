using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IRatingService
{
    Task AddRatingAsync(RatingDto ratingDto, string userId, CancellationToken cancellationToken);
    Task<double?> GetAverageRatingAsync(Guid clothingItemId, CancellationToken cancellationToken);
    Task<RatingDto?> GetUserRatingAsync(string userId, Guid clothingItemId, CancellationToken cancellationToken);
}
