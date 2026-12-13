using FashionClothesAndTrends.Application.DTOs;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface ICommentService
{
    Task<CommentDto> AddCommentAsync(CommentDto commentDto, string userId);
    Task RemoveCommentAsync(Guid commentId, string userId);
    Task<IEnumerable<CommentDto>> GetCommentsForClothingItemAsync(Guid clothingItemId);
    Task<IEnumerable<CommentDto>> GetCommentsByUserIdAsync(string userId);
}
