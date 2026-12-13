using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IBasketService
{
    Task<CustomerBasket?> GetBasketAsync(string userId, string basketId);
    Task<CustomerBasket?> UpdateBasketAsync(string userId, CustomerBasket basket);
    Task<bool> DeleteBasketAsync(string userId, string basketId);
}
