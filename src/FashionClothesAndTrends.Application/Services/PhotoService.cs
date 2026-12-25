using AutoMapper;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FashionClothesAndTrends.Application.Services;

public class PhotoService : IPhotoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly Cloudinary _cloudinary;

    public PhotoService(IOptions<CloudinarySettings> config, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;

        var acc = new Account(
            config.Value.CloudName,
            config.Value.ApiKey,
            config.Value.ApiSecret);

        _cloudinary = new Cloudinary(acc);
    }

    public async Task<UserPhotoDto> GetUserPhotoByIdAsync(Guid userPhotoId, CancellationToken cancellationToken)
    {
        var userPhoto = await _unitOfWork.PhotoRepository.GetUserPhotoByIdAsync(userPhotoId, cancellationToken);

        if (userPhoto == null)
        {
            throw new NotFoundException("User photo not found.");
        }

        return _mapper.Map<UserPhotoDto>(userPhoto);
    }

    public async Task<ClothingItemPhotoDto> GetClothingItemPhotoByIdAsync(Guid clothingItemPhotoId,
        CancellationToken cancellationToken)
    {
        var clothingItemPhoto = await _unitOfWork.PhotoRepository.GetClothingItemPhotoByIdAsync(clothingItemPhotoId,
            cancellationToken);

        if (clothingItemPhoto == null)
        {
            throw new NotFoundException("Clothing item photo not found.");
        }

        return _mapper.Map<ClothingItemPhotoDto>(clothingItemPhoto);
    }

    public async Task<PhotoUploadResultDto> AddPhotoAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var uploadResult = new ImageUploadResult();

        if (file.Length > 0)
        {
            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Transformation = new Transformation().Height(500).Width(500).Crop("fill").Gravity("face"),
                Folder = "FashionClothesAndTrends"
            };
            uploadResult = await _cloudinary.UploadAsync(uploadParams, cancellationToken);
        }

        return new PhotoUploadResultDto
        {
            PublicId = uploadResult.PublicId,
            SecureUrl = uploadResult.SecureUrl?.AbsoluteUri,
            ErrorMessage = uploadResult.Error?.Message
        };
    }

    public async Task DeleteUserPhotoByIdAsync(Guid userPhotoId, CancellationToken cancellationToken)
    {
        var userPhoto = await _unitOfWork.PhotoRepository.GetUserPhotoByIdAsync(userPhotoId, cancellationToken);
        if (userPhoto == null) throw new NotFoundException("User photo does not exist");

        if (userPhoto.PublicId != null)
        {
            var deleteParams = new DeletionParams(userPhoto.PublicId);
            var result = await _cloudinary.DestroyAsync(deleteParams);

            if (result.Result == "ok")
            {
                _unitOfWork.PhotoRepository.RemoveUserPhoto(userPhoto);
            }
        }
        else
        {
            _unitOfWork.PhotoRepository.RemoveUserPhoto(userPhoto);
        }

        // The image is gone from Cloudinary, so its record must go too, even for a cancelled request.
        await _unitOfWork.SaveAsync(CancellationToken.None);
    }

    public async Task DeleteClothingItemPhotoByIdAsync(Guid clothingItemPhotoId, CancellationToken cancellationToken)
    {
        var clothingItemPhoto = await _unitOfWork.PhotoRepository.GetClothingItemPhotoByIdAsync(clothingItemPhotoId,
            cancellationToken);
        if (clothingItemPhoto == null) throw new NotFoundException("Clothing item photo photo does not exist");

        if (clothingItemPhoto.PublicId != null)
        {
            var deleteParams = new DeletionParams(clothingItemPhoto.PublicId);
            var result = await _cloudinary.DestroyAsync(deleteParams);

            if (result.Result == "ok")
            {
                _unitOfWork.PhotoRepository.RemoveClothingItemPhoto(clothingItemPhoto);
            }
        }
        else
        {
            _unitOfWork.PhotoRepository.RemoveClothingItemPhoto(clothingItemPhoto);
        }

        // The image is gone from Cloudinary, so its record must go too, even for a cancelled request.
        await _unitOfWork.SaveAsync(CancellationToken.None);
    }

    public async Task<PhotoDeletionResultDto> DeletePhotoAsync(string publicId)
    {
        var deleteParams = new DeletionParams(publicId);
        var result = await _cloudinary.DestroyAsync(deleteParams);

        return new PhotoDeletionResultDto
        {
            Succeeded = result.Result == "ok",
            ErrorMessage = result.Error?.Message
        };
    }
}
