using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class FavoritesController : BaseApiController
{
    private readonly IFavoriteItemService _favoriteItemService;

    public FavoritesController(IFavoriteItemService favoriteItemService)
    {
        _favoriteItemService = favoriteItemService;
    }

    [HttpPost("{clothingItemId}")]
    public async Task<ActionResult> AddFavorite(Guid clothingItemId, CancellationToken cancellationToken)
    {
        await _favoriteItemService.AddFavoriteAsync(clothingItemId, User.GetUserId(), cancellationToken);
        return Ok();
    }

    [HttpDelete("{clothingItemId}")]
    public async Task<ActionResult> RemoveFavorite(Guid clothingItemId, CancellationToken cancellationToken)
    {
        await _favoriteItemService.RemoveFavoriteAsync(clothingItemId, User.GetUserId(), cancellationToken);
        return NoContent();
    }

    [HttpGet("user")]
    public async Task<ActionResult<IEnumerable<FavoriteItemDto>>> GetFavoritesByUserId(
        CancellationToken cancellationToken)
    {
        return Ok(await _favoriteItemService.GetFavoritesByUserIdAsync(User.GetUserId(), cancellationToken));
    }

    [HttpGet("{clothingItemId}/isFavorite")]
    public async Task<ActionResult<bool>> IsFavorite(Guid clothingItemId, CancellationToken cancellationToken)
    {
        return Ok(await _favoriteItemService.IsFavoriteAsync(clothingItemId, User.GetUserId(), cancellationToken));
    }
}
