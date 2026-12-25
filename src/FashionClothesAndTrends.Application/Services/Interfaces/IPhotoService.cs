using FashionClothesAndTrends.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IPhotoService
{
    Task<UserPhotoDto> GetUserPhotoByIdAsync(Guid userPhotoId, CancellationToken cancellationToken);
    Task<ClothingItemPhotoDto> GetClothingItemPhotoByIdAsync(Guid clothingItemPhotoId,
        CancellationToken cancellationToken);

    Task<PhotoUploadResultDto> AddPhotoAsync(IFormFile file, CancellationToken cancellationToken);

    Task DeleteUserPhotoByIdAsync(Guid userPhotoId, CancellationToken cancellationToken);
    Task DeleteClothingItemPhotoByIdAsync(Guid clothingItemPhotoId, CancellationToken cancellationToken);
    Task<PhotoDeletionResultDto> DeletePhotoAsync(string publicId);
}
