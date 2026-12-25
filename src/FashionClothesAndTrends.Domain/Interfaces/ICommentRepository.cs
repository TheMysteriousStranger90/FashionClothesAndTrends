using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Domain.Interfaces;

public interface ICommentRepository : IGenericRepository<Comment>
{
    Task AddCommentToClothingItemAsync(Comment comment);
    Task RemoveCommentAsync(Comment comment);
    Task<IEnumerable<Comment>> GetCommentsForClothingItemIdAsync(Guid clothingItemId,
        CancellationToken cancellationToken);
    Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(string userId, CancellationToken cancellationToken);
}
