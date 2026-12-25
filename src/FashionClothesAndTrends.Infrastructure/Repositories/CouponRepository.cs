using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class CouponRepository : GenericRepository<Coupon>, ICouponRepository
{
    public CouponRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Coupon>> GetAllCouponsAsync(CancellationToken cancellationToken)
    {
        return await Context.Coupons.ToListAsync(cancellationToken);
    }

    public Task CreateCouponAsync(Coupon coupon)
    {
        Context.Coupons.Add(coupon);
        return Task.CompletedTask;
    }
}
