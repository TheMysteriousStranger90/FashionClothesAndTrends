using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class LikesController : BaseApiController
{
    private readonly ILikeDislikeService _likeDislikeService;

    public LikesController(ILikeDislikeService likeDislikeService)
    {
        _likeDislikeService = likeDislikeService;
    }

    [HttpPost]
    public async Task<ActionResult> AddLikeDislike(LikeDislikeDto likeDislikeDto, CancellationToken cancellationToken)
    {
        await _likeDislikeService.AddLikeDislikeAsync(likeDislikeDto, User.GetUserId(), cancellationToken);
        return Ok();
    }

    [HttpDelete("{likeDislikeId}")]
    public async Task<ActionResult> RemoveLikeDislike(Guid likeDislikeId, CancellationToken cancellationToken)
    {
        await _likeDislikeService.RemoveLikeDislikeAsync(likeDislikeId, User.GetUserId(), cancellationToken);
        return NoContent();
    }

    [HttpGet("users/{userId}")]
    public async Task<ActionResult<IEnumerable<LikeDislikeDto>>> GetLikesDislikesByUserId(string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await _likeDislikeService.GetLikesDislikesByUserIdAsync(userId, cancellationToken));
    }

    [HttpGet("comments/{commentId}")]
    public async Task<ActionResult<IEnumerable<LikeDislikeDto>>> GetLikesDislikesByCommentId(Guid commentId,
        CancellationToken cancellationToken)
    {
        return Ok(await _likeDislikeService.GetLikesDislikesByCommentIdAsync(commentId, cancellationToken));
    }

    [HttpGet("comments/{commentId}/likes")]
    public async Task<ActionResult<int>> GetLikesCount(Guid commentId, CancellationToken cancellationToken)
    {
        return Ok(await _likeDislikeService.CountLikesAsync(commentId, cancellationToken));
    }

    [HttpGet("comments/{commentId}/dislikes")]
    public async Task<ActionResult<int>> GetDislikesCount(Guid commentId, CancellationToken cancellationToken)
    {
        return Ok(await _likeDislikeService.CountDislikesAsync(commentId, cancellationToken));
    }
}
