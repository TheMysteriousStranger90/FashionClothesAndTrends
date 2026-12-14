using System.Diagnostics.CodeAnalysis;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Specifications
{
    public class ClothingItemWithFiltersForCountSpecificication : BaseSpecification<ClothingItem>
    {
        [SuppressMessage("Globalization", "CA1304", Justification = "Expression is translated to SQL LOWER(); .NET culture rules do not apply.")]
        [SuppressMessage("Globalization", "CA1311", Justification = "Expression is translated to SQL LOWER(); .NET culture rules do not apply.")]
        [SuppressMessage("Performance", "CA1862", Justification = "StringComparison overloads are not translatable by EF Core.")]
        public ClothingItemWithFiltersForCountSpecificication(ClothingSpecParams clothingParams)
            : base(x =>
                (string.IsNullOrEmpty(clothingParams.Search) || x.Name.ToLower().Contains(clothingParams.Search)) &&
                (!clothingParams.ClothingBrandId.HasValue || x.ClothingBrandId == clothingParams.ClothingBrandId) &&
                (!clothingParams.Gender.HasValue || x.Gender == clothingParams.Gender) &&
                (!clothingParams.Size.HasValue || x.Size == clothingParams.Size) &&
                (!clothingParams.Category.HasValue || x.Category == clothingParams.Category)
            )
        {
        }
    }
}
