using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class WishlistController : BaseApiController
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpPost("{wishlistName}")]
    public async Task<ActionResult> CreateWishlist(string wishlistName, CancellationToken cancellationToken)
    {
        await _wishlistService.CreateWishlistAsync(User.GetUserId(), wishlistName, cancellationToken);
        return Ok();
    }

    [HttpGet("user")]
    public async Task<ActionResult<IEnumerable<WishlistDto>>> GetWishlistsByUserId(CancellationToken cancellationToken)
    {
        return Ok(await _wishlistService.GetWishlistsByUserIdAsync(User.GetUserId(), cancellationToken));
    }

    [HttpGet("name/{wishlistName}")]
    public async Task<ActionResult<WishlistDto>> GetWishlistByName(string wishlistName,
        CancellationToken cancellationToken)
    {
        return Ok(await _wishlistService.GetWishlistByNameAsync(User.GetUserId(), wishlistName, cancellationToken));
    }

    [HttpDelete("{wishlistId}")]
    public async Task<ActionResult> DeleteWishlist(Guid wishlistId, CancellationToken cancellationToken)
    {
        await _wishlistService.DeleteWishlistAsync(wishlistId, User.GetUserId(), cancellationToken);
        return NoContent();
    }

    [HttpPost("{wishlistId}/items/{clothingItemId}")]
    public async Task<ActionResult<WishlistItemDto>> AddItemToWishlist(Guid wishlistId, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        return Ok(await _wishlistService.AddItemToWishlistAsync(User.GetUserId(), clothingItemId, wishlistId,
            cancellationToken));
    }

    [HttpDelete("{wishlistId}/items/{itemId}")]
    public async Task<ActionResult> RemoveItemFromWishlist(Guid wishlistId, Guid itemId,
        CancellationToken cancellationToken)
    {
        await _wishlistService.RemoveItemFromWishlistAsync(wishlistId, itemId, User.GetUserId(), cancellationToken);
        return NoContent();
    }
}
