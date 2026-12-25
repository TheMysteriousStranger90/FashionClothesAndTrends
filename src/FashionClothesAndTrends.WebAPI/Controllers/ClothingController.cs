using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Specifications;
using FashionClothesAndTrends.WebAPI.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

public class ClothingController : BaseApiController
{
    private readonly IClothingItemService _clothingItemService;

    public ClothingController(IClothingItemService clothingItemService)
    {
        _clothingItemService = clothingItemService;
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClothingItemDto>> GetClothingItem(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _clothingItemService.GetClothingItemById(id, cancellationToken));
    }

    [AllowAnonymous]
    [Cached(60)]
    [HttpGet]
    public async Task<ActionResult<Pagination<ClothingItemDto>>> GetClothingItems(
        [FromQuery] ClothingSpecParams clothingSpecParams, CancellationToken cancellationToken)
    {
        return Ok(await _clothingItemService.GetClothingItems(clothingSpecParams, cancellationToken));
    }

    [AllowAnonymous]
    [HttpGet("brands")]
    public async Task<ActionResult<IReadOnlyList<ClothingBrandDto>>> GetClothingBrandS(
        CancellationToken cancellationToken)
    {
        return Ok(await _clothingItemService.GetClothingBrands(cancellationToken));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("brands")]
    public async Task<ActionResult> AddClothingBrandAsync([FromBody] CreateClothingBrandDto createClothingBrandDto,
        CancellationToken cancellationToken)
    {
        await _clothingItemService.AddClothingBrandAsync(createClothingBrandDto, cancellationToken);
        return Ok();
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("items")]
    public async Task<ActionResult> AddClothingItemAsync([FromBody] CreateClothingItemDto createClothingItemDto,
        CancellationToken cancellationToken)
    {
        await _clothingItemService.AddClothingItemAsync(createClothingItemDto, cancellationToken);
        return Ok();
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpDelete("{clothingItemId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> RemoveClothingItem(Guid clothingItemId, CancellationToken cancellationToken)
    {
        await _clothingItemService.RemoveClothingItemAsync(clothingItemId, cancellationToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("all")]
    public async Task<ActionResult<IReadOnlyList<ClothingItemDto>>> GetAllClothingItems(
        CancellationToken cancellationToken)
    {
        return Ok(await _clothingItemService.GetAllClothingItemsAsync(cancellationToken));
    }
}
