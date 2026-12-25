using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize(Policy = "RequireAdminRole")]
public class CouponController : BaseApiController
{
    private readonly ICouponService _couponService;

    public CouponController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpPost]
    public async Task<ActionResult> CreateCoupon(CreateCouponDto couponDto, CancellationToken cancellationToken)
    {
        await _couponService.CreateCouponAsync(couponDto, cancellationToken);
        return Ok();
    }

    [HttpPost("apply")]
    public async Task<ActionResult> ApplyCouponToClothingItem(ApplyCouponDto applyCouponDto,
        CancellationToken cancellationToken)
    {
        await _couponService.ApplyCouponToClothingItemAsync(applyCouponDto.ClothingItemId,
            applyCouponDto.CouponCodeId, cancellationToken);
        return Ok();
    }

    [HttpGet("all")]
    public async Task<ActionResult<IReadOnlyList<CouponDto>>> GetAllCoupons(CancellationToken cancellationToken)
    {
        return Ok(await _couponService.GetAllCouponsAsync(cancellationToken));
    }
}
