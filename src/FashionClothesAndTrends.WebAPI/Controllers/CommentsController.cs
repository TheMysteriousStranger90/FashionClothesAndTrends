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
    public async Task<ActionResult> AddComment(CommentDto commentDto)
    {
        await _commentService.AddCommentAsync(commentDto, User.GetUserId());
        return Ok();
    }

    [HttpDelete("{commentId}")]
    public async Task<ActionResult> RemoveComment(Guid commentId)
    {
        await _commentService.RemoveCommentAsync(commentId, User.GetUserId());
        return NoContent();
    }

    [HttpGet("clothing/{clothingItemId}")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsForClothingItem(Guid clothingItemId)
    {
        return Ok(await _commentService.GetCommentsForClothingItemAsync(clothingItemId));
    }

    [HttpGet("users/{userId}")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsByUserId(string userId)
    {
        return Ok(await _commentService.GetCommentsByUserIdAsync(userId));
    }
}
