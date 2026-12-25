using FashionClothesAndTrends.Domain.Specifications;
using FluentAssertions;

namespace FashionClothesAndTrends.Infrastructure.Tests.Specifications;

/// <summary>Paging comes straight from the query string; a negative OFFSET makes SQL Server fail the query.</summary>
public class ClothingSpecParamsTests
{
    [Theory]
    [InlineData(-5, 0)]
    [InlineData(0, -1)]
    [InlineData(int.MinValue, int.MinValue)]
    [InlineData(int.MaxValue, int.MaxValue)]
    public void Paging_WithOutOfRangeValues_StaysUsableInSql(int pageIndex, int pageSize)
    {
        var spec = new ClothingItemsWithTypesAndBrandsSpecification(
            new ClothingSpecParams { PageIndex = pageIndex, PageSize = pageSize });

        spec.Skip.Should().BeGreaterThanOrEqualTo(0);
        spec.Take.Should().BeInRange(1, 50);
    }

    [Fact]
    public void Paging_WithNormalValues_IsUnchanged()
    {
        var spec = new ClothingItemsWithTypesAndBrandsSpecification(
            new ClothingSpecParams { PageIndex = 3, PageSize = 12 });

        spec.Skip.Should().Be(24);
        spec.Take.Should().Be(12);
    }
}
