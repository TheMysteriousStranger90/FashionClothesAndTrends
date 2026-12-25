using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

/// <summary>
/// Resolves the catalogue items behind a basket. Prices always come from here, never from the
/// basket the client sent, and every item is loaded in one query instead of one query per line.
/// </summary>
internal static class BasketProducts
{
    public static async Task<IReadOnlyDictionary<Guid, ClothingItem>> LoadAsync(IUnitOfWork unitOfWork,
        IReadOnlyCollection<BasketItem> basketItems, CancellationToken cancellationToken)
    {
        if (basketItems.Count == 0)
        {
            throw new BadRequestException("The basket is empty.", "basket.empty");
        }

        if (basketItems.Any(item => item.Quantity <= 0))
        {
            throw new BadRequestException("Every basket line needs a quantity of at least one.",
                "basket.invalid-quantity");
        }

        var ids = basketItems.Select(item => item.Id).Distinct().ToList();
        var products = await unitOfWork.ClothingItemRepository.GetClothingItemsByIdsAsync(ids, cancellationToken);
        var byId = products.ToDictionary(product => product.Id);

        var missing = ids.FirstOrDefault(id => !byId.ContainsKey(id));
        if (missing != Guid.Empty)
        {
            throw new NotFoundException($"Clothing item '{missing}' is no longer available.", "basket.item-unavailable");
        }

        return byId;
    }

    /// <summary>Sum of the lines at their discounted prices, without delivery.</summary>
    public static decimal Subtotal(IEnumerable<BasketItem> basketItems,
        IReadOnlyDictionary<Guid, ClothingItem> products) =>
        basketItems.Sum(item => products[item.Id].GetFinalPrice() * item.Quantity);
}
