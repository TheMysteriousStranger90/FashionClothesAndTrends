using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface ILikeDislikeService
{
    Task AddLikeDislikeAsync(LikeDislikeDto likeDislikeDto, string userId, CancellationToken cancellationToken);
    Task RemoveLikeDislikeAsync(Guid likeDislikeId, string userId, CancellationToken cancellationToken);
    Task<IEnumerable<LikeDislikeDto>> GetLikesDislikesByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<IEnumerable<LikeDislikeDto>> GetLikesDislikesByCommentIdAsync(Guid commentId,
        CancellationToken cancellationToken);
    Task<int> CountLikesAsync(Guid commentId, CancellationToken cancellationToken);
    Task<int> CountDislikesAsync(Guid commentId, CancellationToken cancellationToken);
}
