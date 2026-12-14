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
    public async Task<ActionResult> AddFavorite(Guid clothingItemId)
    {
        await _favoriteItemService.AddFavoriteAsync(clothingItemId, User.GetUserId());
        return Ok();
    }

    [HttpDelete("{clothingItemId}")]
    public async Task<ActionResult> RemoveFavorite(Guid clothingItemId)
    {
        await _favoriteItemService.RemoveFavoriteAsync(clothingItemId, User.GetUserId());
        return NoContent();
    }

    [HttpGet("user")]
    public async Task<ActionResult<IEnumerable<FavoriteItemDto>>> GetFavoritesByUserId()
    {
        return Ok(await _favoriteItemService.GetFavoritesByUserIdAsync(User.GetUserId()));
    }

    [HttpGet("{clothingItemId}/isFavorite")]
    public async Task<ActionResult<bool>> IsFavorite(Guid clothingItemId)
    {
        return Ok(await _favoriteItemService.IsFavoriteAsync(clothingItemId, User.GetUserId()));
    }
}
