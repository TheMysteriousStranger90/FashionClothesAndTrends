using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface ILikeDislikeRepository : IGenericRepository<LikeDislike>
{
    Task AddLikeToCommentAsync(LikeDislike likeDislike);
    Task<IEnumerable<LikeDislike>> GetLikesDislikesByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<IEnumerable<LikeDislike>> GetLikesDislikesByCommentIdAsync(Guid commentId,
        CancellationToken cancellationToken);
    Task<int> CountLikesAsync(Guid commentId, CancellationToken cancellationToken);
    Task<int> CountDislikesAsync(Guid commentId, CancellationToken cancellationToken);
}
