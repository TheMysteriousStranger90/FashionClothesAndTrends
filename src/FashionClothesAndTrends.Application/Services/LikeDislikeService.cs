using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

public class LikeDislikeService : ILikeDislikeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public LikeDislikeService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task AddLikeDislikeAsync(LikeDislikeDto likeDislikeDto, string userId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(likeDislikeDto);

        // One reaction per user and comment: a second click changes it instead of counting again.
        var existing = await _unitOfWork.LikeDislikeRepository.GetByConditionAsync(
            ld => ld.CommentId == likeDislikeDto.CommentId && ld.UserId == userId, cancellationToken);
        if (existing != null)
        {
            existing.IsLike = likeDislikeDto.IsLike;
            await _unitOfWork.SaveAsync(cancellationToken);
            return;
        }

        var likeDislike = new LikeDislike
        {
            IsLike = likeDislikeDto.IsLike,
            CommentId = likeDislikeDto.CommentId,
            UserId = userId
        };

        await _unitOfWork.LikeDislikeRepository.AddLikeToCommentAsync(likeDislike);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task RemoveLikeDislikeAsync(Guid likeDislikeId, string userId, CancellationToken cancellationToken)
    {
        // Scoped to the caller: someone else's reaction is answered exactly like a missing one.
        var likeDislike = await _unitOfWork.LikeDislikeRepository.GetByConditionAsync(
                              ld => ld.Id == likeDislikeId && ld.UserId == userId, cancellationToken)
                          ?? throw new NotFoundException("Like/Dislike not found.");

        _unitOfWork.LikeDislikeRepository.Delete(likeDislike);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task<IEnumerable<LikeDislikeDto>> GetLikesDislikesByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        var likesDislikes = await _unitOfWork.LikeDislikeRepository.GetLikesDislikesByUserIdAsync(userId,
            cancellationToken);
        if (likesDislikes == null || !likesDislikes.Any())
        {
            throw new NotFoundException("No likes/dislikes found for this user.");
        }

        return _mapper.Map<IEnumerable<LikeDislikeDto>>(likesDislikes);
    }

    public async Task<IEnumerable<LikeDislikeDto>> GetLikesDislikesByCommentIdAsync(Guid commentId,
        CancellationToken cancellationToken)
    {
        var likesDislikes = await _unitOfWork.LikeDislikeRepository.GetLikesDislikesByCommentIdAsync(commentId,
            cancellationToken);
        if (likesDislikes == null || !likesDislikes.Any())
        {
            throw new NotFoundException("No likes/dislikes found for this comment.");
        }

        return _mapper.Map<IEnumerable<LikeDislikeDto>>(likesDislikes);
    }

    public async Task<int> CountLikesAsync(Guid commentId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.LikeDislikeRepository.CountLikesAsync(commentId, cancellationToken);
    }

    public async Task<int> CountDislikesAsync(Guid commentId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.LikeDislikeRepository.CountDislikesAsync(commentId, cancellationToken);
    }
}
