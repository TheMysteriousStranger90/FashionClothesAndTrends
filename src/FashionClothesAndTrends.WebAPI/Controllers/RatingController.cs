using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class RatingController : BaseApiController
{
    private readonly IRatingService _ratingService;

    public RatingController(IRatingService ratingService)
    {
        _ratingService = ratingService;
    }

    [HttpPost]
    public async Task<ActionResult> AddRating(RatingDto ratingDto, CancellationToken cancellationToken)
    {
        await _ratingService.AddRatingAsync(ratingDto, User.GetUserId(), cancellationToken);
        return Ok();
    }

    [HttpGet("clothing/{clothingItemId}/average")]
    public async Task<ActionResult<double?>> GetAverageRating(Guid clothingItemId, CancellationToken cancellationToken)
    {
        return Ok(await _ratingService.GetAverageRatingAsync(clothingItemId, cancellationToken));
    }

    [HttpGet("user-rating/{clothingItemId}")]
    public async Task<ActionResult<RatingDto?>> GetUserRating(Guid clothingItemId, CancellationToken cancellationToken)
    {
        return Ok(await _ratingService.GetUserRatingAsync(User.GetUserId(), clothingItemId, cancellationToken));
    }
}
