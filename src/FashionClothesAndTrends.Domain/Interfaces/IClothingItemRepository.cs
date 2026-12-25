using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface IClothingItemRepository : IGenericRepository<ClothingItem>
{
    Task<ClothingItem?> GetClothingByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingItem>> GetClothingAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingBrand>> GetClothingBrandsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingItem>> GetClothingByGenderAsync(Gender gender, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingItem>> GetClothingBySizeAsync(Size size, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingItem>> GetClothingByCategoryAsync(Category category,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ClothingItem>> GetClothingByFiltersAsync(Gender? gender, Size? size,
        Category? category, CancellationToken cancellationToken);

    Task<IReadOnlyList<ClothingItem>> GetAllClothingItemsAsync(CancellationToken cancellationToken);

    /// <summary>Loads the given items with their photos in a single query (no tracking).</summary>
    Task<IReadOnlyList<ClothingItem>> GetClothingItemsByIdsAsync(IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);
}
