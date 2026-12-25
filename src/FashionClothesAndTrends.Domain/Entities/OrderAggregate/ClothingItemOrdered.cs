namespace FashionClothesAndTrends.Domain.Entities.OrderAggregate;

public class ClothingItemOrdered
{
    public ClothingItemOrdered()
    {
    }

    public ClothingItemOrdered(Guid clothingItemId, string clothingItemName,
        ICollection<ClothingItemPhoto> clothingItemPhotos)
    {
        ClothingItemId = clothingItemId;
        ClothingItemName = clothingItemName;
        MainPictureUrl = clothingItemPhotos.FirstOrDefault(p => p.IsMain)?.Url
                         ?? clothingItemPhotos.FirstOrDefault()?.Url;
    }

    public Guid ClothingItemId { get; set; }
    public string ClothingItemName { get; set; } = null!;

    /// <summary>The picture at the time of purchase; it stays with the order when the product changes.</summary>
    public string? MainPictureUrl { get; set; }
}
