using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface ICouponService
{
    Task CreateCouponAsync(CreateCouponDto couponDto, CancellationToken cancellationToken);
    Task ApplyCouponToClothingItemAsync(Guid clothingItemId, Guid couponCodeId, CancellationToken cancellationToken);
    Task<IEnumerable<CouponDto>> GetAllCouponsAsync(CancellationToken cancellationToken);
}
