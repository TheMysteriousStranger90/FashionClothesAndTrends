using System.Security.Cryptography;
using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;

namespace FashionClothesAndTrends.Application.Services;

public class CouponService : ICouponService
{
    private const string CodeAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int CodeLength = 10;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IDiscountNotificationSender _discountNotificationSender;

    public CouponService(IUnitOfWork unitOfWork, IMapper mapper,
        IDiscountNotificationSender discountNotificationSender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _discountNotificationSender = discountNotificationSender;
    }

    public async Task<IEnumerable<CouponDto>> GetAllCouponsAsync(CancellationToken cancellationToken)
    {
        var coupons = await _unitOfWork.CouponRepository.GetAllCouponsAsync(cancellationToken);
        return _mapper.Map<IEnumerable<CouponDto>>(coupons);
    }

    public async Task CreateCouponAsync(CreateCouponDto couponDto, CancellationToken cancellationToken)
    {
        var coupon = _mapper.Map<Coupon>(couponDto);
        // Coupon codes are bearer secrets, so they come from a cryptographic RNG, not System.Random.
        coupon.Code = RandomNumberGenerator.GetString(CodeAlphabet, CodeLength);
        coupon.IsActive = true;

        await _unitOfWork.CouponRepository.CreateCouponAsync(coupon);
        await _unitOfWork.SaveAsync(cancellationToken);
    }

    public async Task ApplyCouponToClothingItemAsync(Guid clothingItemId, Guid couponCodeId,
        CancellationToken cancellationToken)
    {
        var clothingItem = await _unitOfWork.ClothingItemRepository.GetClothingByIdAsync(clothingItemId,
            cancellationToken)
                           ?? throw new NotFoundException("Clothing item not found");

        var coupon = await _unitOfWork.CouponRepository.GetByIdAsync(couponCodeId, cancellationToken);
        if (coupon == null || !coupon.IsActive || coupon.ExpiryDate <= DateTime.UtcNow)
        {
            throw new NotFoundException("Coupon not found or expired");
        }

        clothingItem.Discount = coupon.DiscountPercentage;

        // Tell everyone who wishlisted the item, once, at the moment the discount appears.
        var wishlists = await _unitOfWork.WishlistRepository.GetWishlistsByClothingItemIdAsync(clothingItemId,
            cancellationToken);
        var notifications = wishlists
            .Select(wishlist => wishlist.UserId)
            .Distinct()
            .Select(userId => new Notification
            {
                UserId = userId,
                Text = $"A {coupon.DiscountPercentage}% discount is now available on {clothingItem.Name} from your wishlist.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        foreach (var notification in notifications)
        {
            await _unitOfWork.NotificationRepository.AddNotificationAsync(notification);
        }

        await _unitOfWork.SaveAsync(cancellationToken);

        // Push only after the discount and the notifications are committed.
        foreach (var notification in notifications)
        {
            await _discountNotificationSender.SendDiscountNotificationAsync(notification.UserId,
                _mapper.Map<NotificationDto>(notification));
        }
    }
}
