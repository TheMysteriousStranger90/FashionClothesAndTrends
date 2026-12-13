namespace FashionClothesAndTrends.Domain.Common;

public static class Money
{
    /// <summary>
    /// Converts an amount to the smallest currency unit (cents) the way payment providers expect:
    /// rounded half away from zero, never truncated (truncating turned $5.99 shipping into $5.00).
    /// </summary>
    public static long ToMinorUnits(decimal amount) =>
        (long)decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);

    /// <summary>Rounds an amount to whole cents.</summary>
    public static decimal RoundToCents(decimal amount) =>
        decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
}
