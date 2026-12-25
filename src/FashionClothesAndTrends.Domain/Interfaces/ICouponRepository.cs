using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface ICouponRepository : IGenericRepository<Coupon>
{
    Task<IReadOnlyList<Coupon>> GetAllCouponsAsync(CancellationToken cancellationToken);
    Task CreateCouponAsync(Coupon coupon);
}
