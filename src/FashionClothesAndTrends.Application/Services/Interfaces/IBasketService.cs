using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IBasketService
{
    Task<CustomerBasket?> GetBasketAsync(string userId, string basketId, CancellationToken cancellationToken);
    Task<CustomerBasket?> UpdateBasketAsync(string userId, CustomerBasket basket, CancellationToken cancellationToken);
    Task<bool> DeleteBasketAsync(string userId, string basketId, CancellationToken cancellationToken);
}
