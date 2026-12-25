using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class CommentsController : BaseApiController
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost]
    public async Task<ActionResult> AddComment(CommentDto commentDto, CancellationToken cancellationToken)
    {
        await _commentService.AddCommentAsync(commentDto, User.GetUserId(), cancellationToken);
        return Ok();
    }

    [HttpDelete("{commentId}")]
    public async Task<ActionResult> RemoveComment(Guid commentId, CancellationToken cancellationToken)
    {
        await _commentService.RemoveCommentAsync(commentId, User.GetUserId(), cancellationToken);
        return NoContent();
    }

    [HttpGet("clothing/{clothingItemId}")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsForClothingItem(Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return Ok(await _commentService.GetCommentsForClothingItemAsync(clothingItemId, cancellationToken));
    }

    [HttpGet("users/{userId}")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsByUserId(string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await _commentService.GetCommentsByUserIdAsync(userId, cancellationToken));
    }
}
