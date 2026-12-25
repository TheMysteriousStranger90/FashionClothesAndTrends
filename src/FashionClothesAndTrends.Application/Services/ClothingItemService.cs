using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Specifications;

namespace FashionClothesAndTrends.Application.Services;

public class ClothingItemService : IClothingItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPhotoService _photoService;

    public ClothingItemService(IUnitOfWork unitOfWork, IMapper mapper, IPhotoService photoService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _photoService = photoService;
    }

    public async Task<ClothingItemDto> GetClothingItemById(Guid clothingItemId, CancellationToken cancellationToken)
    {
        var spec = new ClothingItemsWithTypesAndBrandsSpecification(clothingItemId);

        var clothingItem = await _unitOfWork.GenericRepository<ClothingItem>().GetEntityWithSpec(spec,
            cancellationToken);

        if (clothingItem == null) throw new NotFoundException("ClothingItem not found.");

        return _mapper.Map<ClothingItem, ClothingItemDto>(clothingItem);
    }

    public async Task<Pagination<ClothingItemDto>> GetClothingItems(ClothingSpecParams clothingSpecParams,
        CancellationToken cancellationToken)
    {
        var spec = new ClothingItemsWithTypesAndBrandsSpecification(clothingSpecParams);

        var countSpec = new ClothingItemWithFiltersForCountSpecificication(clothingSpecParams);

        var totalItems = await _unitOfWork.GenericRepository<ClothingItem>().CountAsync(countSpec, cancellationToken);

        var clothingItems = await _unitOfWork.GenericRepository<ClothingItem>().ListAsync(spec, cancellationToken);

        var data = _mapper
            .Map<IReadOnlyList<ClothingItem>, IReadOnlyList<ClothingItemDto>>(clothingItems);

        return new Pagination<ClothingItemDto>(clothingSpecParams.PageIndex, clothingSpecParams.PageSize, totalItems,
            data);
    }

    public async Task<IReadOnlyList<ClothingBrandDto>> GetClothingBrands(CancellationToken cancellationToken)
    {
        var brands = await _unitOfWork.GenericRepository<ClothingBrand>().ListAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<ClothingBrandDto>>(brands);
    }

    public async Task<ClothingItemPhotoDto> AddPhotoByClothingItem(PhotoUploadResultDto result, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        var clothingItem = await _unitOfWork.ClothingItemRepository.GetClothingByIdAsync(clothingItemId,
            cancellationToken);
        if (clothingItem == null) throw new NotFoundException("Clothing item not found!");

        if (string.IsNullOrWhiteSpace(result.SecureUrl) || string.IsNullOrWhiteSpace(result.PublicId))
        {
            throw new ConflictException("Photo upload returned incomplete data.");
        }

        var photo = new ClothingItemPhoto
        {
            Url = result.SecureUrl,
            PublicId = result.PublicId
        };

        clothingItem.ClothingItemPhotos.Add(photo);
        await _unitOfWork.SaveAsync(cancellationToken);

        return _mapper.Map<ClothingItemPhotoDto>(photo);
    }

    public async Task SetMainClothingItemPhotoByClothingItem(Guid clothingItemPhotoId, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        var clothingItem = await _unitOfWork.ClothingItemRepository.GetClothingByIdAsync(clothingItemId,
            cancellationToken);
        if (clothingItem == null) throw new NotFoundException("Clothing item not found!");

        var photo = clothingItem.ClothingItemPhotos.FirstOrDefault(p => p?.Id == clothingItemPhotoId);
        if (photo == null) throw new NotFoundException("Photo not found!");

        var currentMain = clothingItem.ClothingItemPhotos.FirstOrDefault(p => p?.IsMain == true);
        if (currentMain != null) currentMain.IsMain = false;

        photo.IsMain = true;
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task DeleteClothingItemPhotoByClothingItem(Guid clothingItemPhotoId, Guid clothingItemId,
        CancellationToken cancellationToken)
    {
        var clothingItem = await _unitOfWork.ClothingItemRepository.GetClothingByIdAsync(clothingItemId,
            cancellationToken);
        if (clothingItem == null) throw new NotFoundException("Clothing item not found!");

        var photo = await _unitOfWork.PhotoRepository.GetClothingItemPhotoByIdAsync(clothingItemPhotoId,
            cancellationToken);

        if (photo == null) throw new NotFoundException("Not Found!");

        if (photo.IsMain) throw new ForbiddenException("You cannot delete your main photo");

        if (photo.PublicId != null)
        {
            var result = await _photoService.DeletePhotoAsync(photo.PublicId);
            if (!result.Succeeded) throw new ConflictException(result.ErrorMessage ?? "Error!");
        }

        // The image is gone from Cloudinary, so its record must go too, even for a cancelled request.
        clothingItem.ClothingItemPhotos.Remove(photo);

        await _unitOfWork.SaveAsync(CancellationToken.None);
    }

    public async Task AddClothingBrandAsync(CreateClothingBrandDto createClothingBrandDto,
        CancellationToken cancellationToken)
    {
        var clothingBrand = _mapper.Map<ClothingBrand>(createClothingBrandDto);
        _unitOfWork.GenericRepository<ClothingBrand>().Add(clothingBrand);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task AddClothingItemAsync(CreateClothingItemDto createClothingItemDto,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(createClothingItemDto.Brand, out var clothingBrandId))
        {
            throw new BadRequestException("Invalid brand ID format.", "catalog.invalid-brand-id");
        }

        var clothingBrandForItem = await _unitOfWork.GenericRepository<ClothingBrand>()
            .GetByIdAsync(clothingBrandId, cancellationToken);

        if (clothingBrandForItem == null)
        {
            throw new NotFoundException($"Clothing brand with ID ''{clothingBrandId}'' not found.");
        }

        var clothingItem = _mapper.Map<ClothingItem>(createClothingItemDto);

        clothingItem.ClothingBrandId = clothingBrandId;
        clothingItem.IsInStock = true;
        clothingItem.CreatedAt = DateTime.UtcNow;

        _unitOfWork.ClothingItemRepository.Add(clothingItem);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task RemoveClothingItemAsync(Guid clothingItemId, CancellationToken cancellationToken)
    {
        var clothingItem = await _unitOfWork.ClothingItemRepository.GetClothingByIdAsync(clothingItemId,
            cancellationToken);
        if (clothingItem == null)
        {
            throw new NotFoundException("Clothing item not found.");
        }

        _unitOfWork.ClothingItemRepository.Delete(clothingItem);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClothingItemDto>> GetAllClothingItemsAsync(CancellationToken cancellationToken)
    {
        var clothingItems = await _unitOfWork.ClothingItemRepository.GetAllClothingItemsAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<ClothingItemDto>>(clothingItems);
    }
}
