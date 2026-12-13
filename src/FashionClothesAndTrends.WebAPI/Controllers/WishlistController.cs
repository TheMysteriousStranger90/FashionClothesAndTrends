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
    public async Task<ActionResult> CreateWishlist(string wishlistName)
    {
        await _wishlistService.CreateWishlistAsync(User.GetUserId(), wishlistName);
        return Ok();
    }

    [HttpGet("user")]
    public async Task<ActionResult<IEnumerable<WishlistDto>>> GetWishlistsByUserId()
    {
        return Ok(await _wishlistService.GetWishlistsByUserIdAsync(User.GetUserId()));
    }

    [HttpGet("name/{wishlistName}")]
    public async Task<ActionResult<WishlistDto>> GetWishlistByName(string wishlistName)
    {
        return Ok(await _wishlistService.GetWishlistByNameAsync(User.GetUserId(), wishlistName));
    }

    [HttpDelete("{wishlistId}")]
    public async Task<ActionResult> DeleteWishlist(Guid wishlistId)
    {
        await _wishlistService.DeleteWishlistAsync(wishlistId, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{wishlistId}/items/{clothingItemId}")]
    public async Task<ActionResult<WishlistItemDto>> AddItemToWishlist(Guid wishlistId, Guid clothingItemId)
    {
        return Ok(await _wishlistService.AddItemToWishlistAsync(User.GetUserId(), clothingItemId, wishlistId));
    }

    [HttpDelete("{wishlistId}/items/{itemId}")]
    public async Task<ActionResult> RemoveItemFromWishlist(Guid wishlistId, Guid itemId)
    {
        await _wishlistService.RemoveItemFromWishlistAsync(wishlistId, itemId, User.GetUserId());
        return NoContent();
    }
}
