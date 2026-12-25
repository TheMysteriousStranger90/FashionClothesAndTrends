using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class FavoriteItemRepository : GenericRepository<FavoriteItem>, IFavoriteItemRepository
{
    public FavoriteItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<FavoriteItem>> GetFavoritesByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        return await Context.FavoriteItems
            .Include(f => f.ClothingItem).ThenInclude(ci => ci.ClothingBrand)
            .Include(f => f.ClothingItem).ThenInclude(ci => ci.ClothingItemPhotos)
            .Include(f => f.User)
            .Where(f => f.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsFavoriteAsync(Guid clothingItemId, string userId, CancellationToken cancellationToken)
    {
        return await Context.FavoriteItems
            .AnyAsync(f => f.ClothingItemId == clothingItemId && f.UserId == userId, cancellationToken);
    }

    public async Task<FavoriteItem?> GetByClothingItemIdAndUserIdAsync(Guid clothingItemId, string userId,
        CancellationToken cancellationToken)
    {
        return await Context.FavoriteItems
            .Include(f => f.ClothingItem)
            .Include(f => f.User)
            .FirstOrDefaultAsync(f => f.ClothingItemId == clothingItemId && f.UserId == userId, cancellationToken);
    }
}
