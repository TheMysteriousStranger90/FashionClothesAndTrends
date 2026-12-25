using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.Domain.Specifications;

public class ClothingSpecParams
{
    private const int MaxPageSize = 50;
    // Keeps "rows to skip" within an int whatever number arrives in the query string.
    private const int MaxPageIndex = int.MaxValue / MaxPageSize;

    private int _pageIndex = 1;
    private int _pageSize = 3;

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = Math.Clamp(value, 1, MaxPageIndex);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    public Guid? ClothingBrandId { get; set; }

    public Gender? Gender { get; set; }
    public Size? Size { get; set; }
    public Category? Category { get; set; }

    public string Sort { get; set; } = "name";
    private string _search = "";

    public string Search
    {
        get => _search;
        set => _search = value?.Trim().ToLowerInvariant() ?? string.Empty;
    }
}
