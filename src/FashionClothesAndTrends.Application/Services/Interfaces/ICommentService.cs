using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface ICommentService
{
    Task<CommentDto> AddCommentAsync(CommentDto commentDto, string userId, CancellationToken cancellationToken);
    Task RemoveCommentAsync(Guid commentId, string userId, CancellationToken cancellationToken);
    Task<IEnumerable<CommentDto>> GetCommentsForClothingItemAsync(Guid clothingItemId,
        CancellationToken cancellationToken);
    Task<IEnumerable<CommentDto>> GetCommentsByUserIdAsync(string userId, CancellationToken cancellationToken);
}
