using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
    public CommentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task AddCommentToClothingItemAsync(Comment comment)
    {
        comment.CreatedAt = DateTime.UtcNow;
        Context.Comments.Add(comment);
        return Task.CompletedTask;
    }

    public Task RemoveCommentAsync(Comment comment)
    {
        Context.Comments.Remove(comment);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Comment>> GetCommentsForClothingItemIdAsync(Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return await Context.Comments
            .Include(c => c.User)
            .Where(c => c.ClothingItemId == clothingItemId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(string userId, CancellationToken cancellationToken)
    {
        return await Context.Comments
            .Include(c => c.User)
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}
