using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Domain.Specifications;

namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IClothingItemService
{
    Task<ClothingItemDto> GetClothingItemById(Guid clothingItemId, CancellationToken cancellationToken);
    Task<Pagination<ClothingItemDto>> GetClothingItems(ClothingSpecParams clothingSpecParams,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingBrandDto>> GetClothingBrands(CancellationToken cancellationToken);
    Task<ClothingItemPhotoDto> AddPhotoByClothingItem(PhotoUploadResultDto result, Guid clothingItemId,
        CancellationToken cancellationToken);
    Task SetMainClothingItemPhotoByClothingItem(Guid clothingItemPhotoId, Guid clothingItemId,
        CancellationToken cancellationToken);
    Task DeleteClothingItemPhotoByClothingItem(Guid clothingItemPhotoId, Guid clothingItemId,
        CancellationToken cancellationToken);
    Task AddClothingBrandAsync(CreateClothingBrandDto createClothingBrandDto, CancellationToken cancellationToken);
    Task AddClothingItemAsync(CreateClothingItemDto createClothingItemDto, CancellationToken cancellationToken);
    Task RemoveClothingItemAsync(Guid clothingItemId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClothingItemDto>> GetAllClothingItemsAsync(CancellationToken cancellationToken);
}
