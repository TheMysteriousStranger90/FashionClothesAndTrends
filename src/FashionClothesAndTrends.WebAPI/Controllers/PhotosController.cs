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
    public async Task<ActionResult<UserPhotoDto>> GetUserPhotoById(Guid photoId, CancellationToken cancellationToken)
    {
        return Ok(await _photoService.GetUserPhotoByIdAsync(photoId, cancellationToken));
    }

    [HttpPost("user")]
    public async Task<ActionResult<UserPhotoDto>> AddUserPhoto(IFormFile file, CancellationToken cancellationToken)
    {
        var userName = User.GetRequiredUserName();
        var result = await UploadAsync(file, cancellationToken);

        // The image is already stored at Cloudinary; saving its record must finish even if the client leaves.
        return Ok(await _userService.AddPhotoByUser(result, userName, CancellationToken.None));
    }

    [HttpPost("user/{photoId}/set-main")]
    public async Task<ActionResult> SetMainUserPhoto(Guid photoId, CancellationToken cancellationToken)
    {
        await _userService.SetMainUserPhotoByUser(photoId, User.GetRequiredUserName(), cancellationToken);
        return NoContent();
    }

    [HttpDelete("user/{photoId}")]
    public async Task<ActionResult> DeleteUserPhoto(Guid photoId, CancellationToken cancellationToken)
    {
        await _userService.DeleteUserPhotoByUser(photoId, User.GetRequiredUserName(), cancellationToken);
        return NoContent();
    }

    [HttpGet("clothing-item/{photoId}")]
    public async Task<ActionResult<ClothingItemPhotoDto>> GetClothingItemPhotoById(Guid photoId,
        CancellationToken cancellationToken)
    {
        return Ok(await _photoService.GetClothingItemPhotoByIdAsync(photoId, cancellationToken));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("clothing-item/{clothingItemId}")]
    public async Task<ActionResult<ClothingItemPhotoDto>> AddClothingItemPhoto(Guid clothingItemId, IFormFile file,
        CancellationToken cancellationToken)
    {
        var result = await UploadAsync(file, cancellationToken);
        // The image is already stored at Cloudinary; saving its record must finish even if the client leaves.
        return Ok(await _clothingItemService.AddPhotoByClothingItem(result, clothingItemId, CancellationToken.None));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpPost("clothing-item/{clothingItemId}/photo/{photoId}/set-main")]
    public async Task<ActionResult> SetMainClothingItemPhoto(Guid clothingItemId, Guid photoId,
        CancellationToken cancellationToken)
    {
        await _clothingItemService.SetMainClothingItemPhotoByClothingItem(photoId, clothingItemId, cancellationToken);
        return NoContent();
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpDelete("clothing-item/{clothingItemId}/photo/{photoId}")]
    public async Task<ActionResult> DeleteClothingItemPhoto(Guid clothingItemId, Guid photoId,
        CancellationToken cancellationToken)
    {
        await _clothingItemService.DeleteClothingItemPhotoByClothingItem(photoId, clothingItemId, cancellationToken);
        return NoContent();
    }

    private async Task<PhotoUploadResultDto> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var result = await _photoService.AddPhotoAsync(file, cancellationToken);

        return string.IsNullOrEmpty(result.ErrorMessage)
            ? result
            : throw new BadRequestException(result.ErrorMessage, "photos.upload-failed");
    }
}
