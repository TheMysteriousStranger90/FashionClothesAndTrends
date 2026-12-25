using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class OrderHistoryRepository : GenericRepository<OrderHistory>, IOrderHistoryRepository
{
    public OrderHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<OrderHistory>> GetOrderHistoryByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        return await Context.OrderHistories
            .Include(f => f.OrderItems)
            .Include(f => f.Order)
            .Include(f => f.User)
            .Where(f => f.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<OrderHistory?> GetOrderHistoryForUserAsync(Guid id, string userId,
        CancellationToken cancellationToken)
    {
        return await Context.OrderHistories
            .Include(f => f.OrderItems)
            .Include(f => f.Order)
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
    }

    public override async Task<OrderHistory?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await Context.OrderHistories
            .Include(f => f.OrderItems)
            .Include(f => f.Order)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public override async Task<IReadOnlyList<OrderHistory>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await Context.OrderHistories
            .Include(f => f.OrderItems)
            .Include(f => f.Order)
            .ToListAsync(cancellationToken);
    }
}
