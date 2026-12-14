using FashionClothesAndTrends.Domain.Common;
using FashionClothesAndTrends.Domain.Entities;
using FluentAssertions;

namespace FashionClothesAndTrends.Application.Tests.Pricing;

public class PricingTests
{
    private static ClothingItem Item(decimal price, decimal? discount) =>
        new() { Name = "Coat", Description = "Warm", Price = price, Discount = discount };

    [Theory]
    [InlineData(100.0, null, 100.0)]
    [InlineData(100.0, 0.0, 100.0)]
    [InlineData(100.0, 25.0, 75.0)]
    [InlineData(19.99, 15.0, 16.99)] // 16.9915 rounds to whole cents
    [InlineData(10.05, 50.0, 5.03)] // 5.025 rounds half away from zero
    public void GetFinalPrice_AppliesDiscountAndRoundsToCents(double price, double? discount, double expected)
    {
        var item = Item((decimal)price, discount is null ? null : (decimal)discount.Value);

        item.GetFinalPrice().Should().Be((decimal)expected);
    }

    [Theory]
    [InlineData(5.99, 599L)] // was truncated to 500 before: (long)5.99 * 100
    [InlineData(0.1, 10L)]
    [InlineData(10.005, 1001L)]
    [InlineData(150.0, 15000L)]
    public void ToMinorUnits_RoundsInsteadOfTruncating(double amount, long expectedCents)
    {
        Money.ToMinorUnits((decimal)amount).Should().Be(expectedCents);
    }
}
