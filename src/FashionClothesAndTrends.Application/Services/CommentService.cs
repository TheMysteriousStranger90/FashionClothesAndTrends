using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Extensions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

public class CommentService : ICommentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CommentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CommentDto> AddCommentAsync(CommentDto commentDto, string userId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        // The author always comes from the access token, never from the request body.
        var user = await _unitOfWork.UserManager.FindByIdAsync(userId)
                   ?? throw new NotFoundException("User not found.");

        var comment = new Comment
        {
            Text = commentDto.Text,
            UserId = user.Id,
            ClothingItemId = commentDto.ClothingItemId
        };

        await _unitOfWork.CommentRepository.AddCommentToClothingItemAsync(comment);
        await _unitOfWork.SaveAsync(cancellationToken);

        var result = _mapper.Map<CommentDto>(comment);
        result.Username = user.UserName ?? string.Empty;
        return result;
    }

    public async Task RemoveCommentAsync(Guid commentId, string userId, CancellationToken cancellationToken)
    {
        var comment = await _unitOfWork.CommentRepository.GetByIdAsync(commentId, cancellationToken);
        if (comment == null)
        {
            throw new NotFoundException("Comment not found.");
        }

        var currentUser = await _unitOfWork.UserRepository.GetUserByIdAsync(userId, cancellationToken);
        if (currentUser == null)
        {
            throw new NotFoundException("User not found.");
        }

        var isAdmin = await _unitOfWork.UserManager.IsInRoleAsync(currentUser, "Administrator");

        if (comment.UserId != currentUser.Id && !isAdmin)
        {
            // Comments are public, so the caller can see it exists: 403 rather than 404.
            throw new ForbiddenException("You can only delete your own comments.");
        }

        await _unitOfWork.CommentRepository.RemoveCommentAsync(comment);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsForClothingItemAsync(Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        var comments = await _unitOfWork.CommentRepository.GetCommentsForClothingItemIdAsync(clothingItemId,
            cancellationToken);
        if (comments == null || !comments.Any())
        {
            return Enumerable.Empty<CommentDto>();
        }

        var commentDtos = _mapper.Map<IEnumerable<CommentDto>>(comments);
        foreach (var commentDto in commentDtos)
        {
            commentDto.TimeAgo = commentDto.CreatedAt.DateTimeAgo();
        }

        return commentDtos;
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        var comments = await _unitOfWork.CommentRepository.GetCommentsByUserIdAsync(userId, cancellationToken);
        if (comments == null || !comments.Any())
        {
            throw new NotFoundException("No comments found for this user.");
        }

        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }
}
