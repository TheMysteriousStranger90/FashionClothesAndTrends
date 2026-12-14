using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class PhotosController : BaseApiController
{
    private readonly IUserService _userService;
    private readonly IClothingItemService _clothingItemService;
    private readonly IPhotoService _photoService;

    public PhotosController(IUserService userService, IClothingItemService clothingItemService,
        IPhotoService photoService)
    {
        _userService = userService;
        _clothingItemService = clothingItemService;
        _photoService = photoService;
    }

    [HttpGet("user/{photoId}")]
    public async Task<ActionResult<UserPhotoDto>> GetUserPhotoById(Guid photoId)
    {
        return Ok(await _photoService.GetUserPhotoByIdAsync(photoId));
    }

    [HttpPost("user")]
    public async Task<ActionResult<UserPhotoDto>> AddUserPhoto(IFormFile file)
    {
        var userName = User.GetRequiredUserName();
        var result = await UploadAsync(file);

        return Ok(await _userService.AddPhotoByUser(result, userName));
    }

    [HttpPost("user/{photoId}/set-main")]
    public async Task<ActionResult> SetMainUserPhoto(Guid photoId)
    {
        await _userService.SetMainUserPhotoByUser(photoId, User.GetRequiredUserName());
        return NoContent();
    }

    [HttpDelete("user/{photoId}")]
    public async Task<ActionResult> DeleteUserPhoto(Guid photoId)
    {
        await _userService.DeleteUserPhotoByUser(photoId, User.GetRequiredUserName());
        return NoContent();
    }

    [HttpGet("clothing-item/{photoId}")]
    public async Task<ActionResult<ClothingItemPhotoDto>> GetClothingItemPhotoById(Guid photoId)
    {
        return Ok(await _photoService.GetClothingItemPhotoByIdAsync(photoId));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("clothing-item/{clothingItemId}")]
    public async Task<ActionResult<ClothingItemPhotoDto>> AddClothingItemPhoto(Guid clothingItemId, IFormFile file)
    {
        var result = await UploadAsync(file);
        return Ok(await _clothingItemService.AddPhotoByClothingItem(result, clothingItemId));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("clothing-item/{clothingItemId}/photo/{photoId}/set-main")]
    public async Task<ActionResult> SetMainClothingItemPhoto(Guid clothingItemId, Guid photoId)
    {
        await _clothingItemService.SetMainClothingItemPhotoByClothingItem(photoId, clothingItemId);
        return NoContent();
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpDelete("clothing-item/{clothingItemId}/photo/{photoId}")]
    public async Task<ActionResult> DeleteClothingItemPhoto(Guid clothingItemId, Guid photoId)
    {
        await _clothingItemService.DeleteClothingItemPhotoByClothingItem(photoId, clothingItemId);
        return NoContent();
    }

    private async Task<PhotoUploadResultDto> UploadAsync(IFormFile file)
    {
        var result = await _photoService.AddPhotoAsync(file);

        return string.IsNullOrEmpty(result.ErrorMessage)
            ? result
            : throw new BadRequestException(result.ErrorMessage, "photos.upload-failed");
    }
}
