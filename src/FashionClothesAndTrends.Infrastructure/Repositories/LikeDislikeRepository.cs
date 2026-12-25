using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Repositories;

public class LikeDislikeRepository : GenericRepository<LikeDislike>, ILikeDislikeRepository
{
    public LikeDislikeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task AddLikeToCommentAsync(LikeDislike likeDislike)
    {
        likeDislike.CreatedAt = DateTime.UtcNow;
        Context.LikesDislikes.Add(likeDislike);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<LikeDislike>> GetLikesDislikesByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        return await Context.LikesDislikes
            .Include(ld => ld.Comment)
            .Where(ld => ld.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<LikeDislike>> GetLikesDislikesByCommentIdAsync(Guid commentId,
        CancellationToken cancellationToken)
    {
        return await Context.LikesDislikes
            .Where(ld => ld.CommentId == commentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountLikesAsync(Guid commentId, CancellationToken cancellationToken)
    {
        return await Context.LikesDislikes
            .CountAsync(ld => ld.CommentId == commentId && ld.IsLike, cancellationToken);
    }

    public async Task<int> CountDislikesAsync(Guid commentId, CancellationToken cancellationToken)
    {
        return await Context.LikesDislikes
            .CountAsync(ld => ld.CommentId == commentId && !ld.IsLike, cancellationToken);
    }
}
