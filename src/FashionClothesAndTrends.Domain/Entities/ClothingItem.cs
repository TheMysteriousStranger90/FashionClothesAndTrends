using FashionClothesAndTrends.Domain.Common;
using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.Domain.Entities;

public class ClothingItem : BaseEntity
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public Gender Gender { get; set; }
    public Size Size { get; set; }
    public Category Category { get; set; }
    public ICollection<Rating> Ratings { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<FavoriteItem> FavoriteItems { get; set; } = [];
    public decimal? Discount { get; set; }
    public bool IsInStock { get; set; }
    public Guid ClothingBrandId { get; set; }
    public ClothingBrand ClothingBrand { get; set; } = null!;
    public ICollection<ClothingItemPhoto> ClothingItemPhotos { get; set; } = [];

    /// <summary>
    /// The price the customer pays for one unit, with the item's discount applied. The basket,
    /// the Stripe payment intent and the order must all use this, or the charge and the order disagree.
    /// </summary>
    public decimal GetFinalPrice() =>
        Discount is > 0
            ? Money.RoundToCents(Price * (100m - Discount.Value) / 100m)
            : Price;
}
