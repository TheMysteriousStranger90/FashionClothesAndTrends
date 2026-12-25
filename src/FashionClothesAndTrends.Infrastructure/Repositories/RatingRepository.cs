using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class RatingRepository : GenericRepository<Rating>, IRatingRepository
{
    public RatingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task AddRatingToClothingItemAsync(Rating rating, CancellationToken cancellationToken)
    {
        var existingRating = await Context.Ratings
            .FirstOrDefaultAsync(r => r.UserId == rating.UserId && r.ClothingItemId == rating.ClothingItemId,
                cancellationToken);

        if (existingRating != null)
        {
            existingRating.Score = rating.Score;
            existingRating.LastUpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var newRating = new Rating
            {
                UserId = rating.UserId,
                ClothingItemId = rating.ClothingItemId,
                Score = rating.Score,
                CreatedAt = DateTime.UtcNow
            };
            Context.Ratings.Add(newRating);
        }
    }

    public async Task UpdateRatingAsync(string userId, Guid clothingItemId, int value,
        CancellationToken cancellationToken)
    {
        var rating = await Context.Ratings
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ClothingItemId == clothingItemId, cancellationToken);

        if (rating != null)
        {
            rating.Score = value;
            rating.LastUpdatedAt = DateTime.UtcNow;
        }
    }

    public async Task<IEnumerable<Rating>> GetRatingsByUserIdAsync(string userId, CancellationToken cancellationToken)
    {
        return await Context.Ratings
            .Where(r => r.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Rating>> GetRatingsByClothingItemIdAsync(Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return await Context.Ratings
            .Where(r => r.ClothingItemId == clothingItemId)
            .ToListAsync(cancellationToken);
    }

    public async Task<double?> GetAverageRatingByClothingItemIdAsync(Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return await Context.Ratings
            .Where(r => r.ClothingItemId == clothingItemId)
            .AverageAsync(r => (double?)r.Score, cancellationToken) ?? 0;
    }

    public async Task<Rating?> GetUserRatingAsync(string userId, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return await Context.Ratings
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ClothingItemId == clothingItemId, cancellationToken);
    }
}
