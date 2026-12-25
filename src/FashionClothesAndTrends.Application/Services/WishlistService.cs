using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WishlistService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<WishlistDto> CreateWishlistAsync(string userId, string name, CancellationToken cancellationToken)
    {
        var existingWishlist = await _unitOfWork.WishlistRepository.GetWishlistByNameAsync(userId, name,
            cancellationToken);
        if (existingWishlist != null)
        {
            throw new ConflictException($"A wishlist named '{name}' already exists.", "wishlists.name-taken");
        }

        var wishlist = await _unitOfWork.WishlistRepository.CreateNewWishlistAsync(userId, name);
        await _unitOfWork.SaveAsync(cancellationToken);
        return _mapper.Map<WishlistDto>(wishlist);
    }

    public async Task<bool> DeleteWishlistAsync(Guid wishlistId, string userId, CancellationToken cancellationToken)
    {
        var wishlist = await _unitOfWork.WishlistRepository.GetWishlistForUserAsync(wishlistId, userId,
            cancellationToken)
                       ?? throw new NotFoundException("Wishlist not found.");

        await _unitOfWork.WishlistRepository.RemoveWishlistAsync(wishlist);
        await _unitOfWork.SaveAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<WishlistDto>> GetWishlistsByUserIdAsync(string userId,
        CancellationToken cancellationToken)
    {
        var wishlists = await _unitOfWork.WishlistRepository.GetWishlistsByUserIdAsync(userId, cancellationToken);
        // Reading is side-effect free; discount notifications are raised when the coupon is applied.
        return _mapper.Map<IReadOnlyList<WishlistDto>>(wishlists);
    }

    public async Task<WishlistDto?> GetWishlistByNameAsync(string userId, string name,
        CancellationToken cancellationToken)
    {
        var wishlist = await _unitOfWork.WishlistRepository.GetWishlistByNameAsync(userId, name, cancellationToken);
        if (wishlist == null)
        {
            throw new NotFoundException($"Wishlist '{name}' not found.");
        }

        return _mapper.Map<WishlistDto>(wishlist);
    }

    public async Task<WishlistItemDto> AddItemToWishlistAsync(string userId, Guid clothingItemId,
        Guid? wishlistId, CancellationToken cancellationToken)
    {
        Wishlist? wishlist = null;

        if (wishlistId.HasValue)
        {
            wishlist = await _unitOfWork.WishlistRepository.GetWishlistForUserAsync(wishlistId.Value, userId,
                cancellationToken)
                       ?? throw new NotFoundException("Wishlist not found.");
        }
        else
        {
            wishlist = await _unitOfWork.WishlistRepository.GetWishlistByNameAsync(userId, "Default",
                cancellationToken);
            if (wishlist == null)
            {
                wishlist = new Wishlist
                {
                    UserId = userId,
                    Name = "Default",
                    Items = new List<WishlistItem>()
                };
                _unitOfWork.WishlistRepository.Add(wishlist);
            }
        }

        var wishlistItem = await _unitOfWork.WishlistRepository.AddItemToWishlistAsync(wishlist!, clothingItemId,
            cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return _mapper.Map<WishlistItemDto>(wishlistItem);
    }

    public async Task<bool> RemoveItemFromWishlistAsync(Guid wishlistId, Guid itemId, string userId,
        CancellationToken cancellationToken)
    {
        var wishlist = await _unitOfWork.WishlistRepository.GetWishlistForUserAsync(wishlistId, userId,
            cancellationToken)
                       ?? throw new NotFoundException("Wishlist not found.");

        var result = await _unitOfWork.WishlistRepository.RemoveItemFromWishlistAsync(wishlist, itemId);
        if (!result)
        {
            throw new NotFoundException("Item not found in this wishlist.");
        }

        await _unitOfWork.SaveAsync(cancellationToken);
        return true;
    }
}
