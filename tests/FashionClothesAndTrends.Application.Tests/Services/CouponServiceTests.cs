using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Mapping;
using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FashionClothesAndTrends.Application.Tests.Services;

public class CouponServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new() { DefaultValue = DefaultValue.Mock };
    private readonly Mock<IDiscountNotificationSender> _sender = new();
    private readonly CouponService _sut;

    public CouponServiceTests()
    {
        _sut = new CouponService(_unitOfWork.Object, new MapperConfiguration(
            cfg => cfg.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper(), _sender.Object);
    }

    [Fact]
    public async Task ApplyCouponToClothingItemAsync_NotifiesEachWishlistOwnerOnceAfterSaving()
    {
        // Arrange
        var item = new ClothingItem { Id = Guid.NewGuid(), Name = "Coat", Description = "Warm", Price = 100m };
        var coupon = new Coupon { Id = Guid.NewGuid(), Code = "SALE20", DiscountPercentage = 20, IsActive = true, ExpiryDate = DateTime.UtcNow.AddDays(1) };
        var added = new List<Notification>();
        var saved = false;

        _unitOfWork.Setup(u => u.ClothingItemRepository.GetClothingByIdAsync(item.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(item);
        _unitOfWork.Setup(u => u.CouponRepository.GetByIdAsync(coupon.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(coupon);
        _unitOfWork.Setup(u => u.WishlistRepository.GetWishlistsByClothingItemIdAsync(item.Id,
            It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new Wishlist { UserId = "alice", Name = "Summer" },
            new Wishlist { UserId = "alice", Name = "Winter" },
            new Wishlist { UserId = "bob", Name = "Gifts" }
        ]);
        _unitOfWork.Setup(u => u.NotificationRepository.AddNotificationAsync(It.IsAny<Notification>()))
            .Callback<Notification>(added.Add).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.SaveAsync(It.IsAny<CancellationToken>())).Callback(() => saved = true).ReturnsAsync(1);
        _sender.Setup(s => s.SendDiscountNotificationAsync(It.IsAny<string>(), It.IsAny<NotificationDto>()))
            .Callback(() => saved.Should().BeTrue("pushes go out only after the commit"))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.ApplyCouponToClothingItemAsync(item.Id, coupon.Id, CancellationToken.None);

        // Assert
        item.Discount.Should().Be(20);
        added.Select(n => n.UserId).Should().BeEquivalentTo(["alice", "bob"]);
        _sender.Verify(s => s.SendDiscountNotificationAsync(It.IsAny<string>(), It.IsAny<NotificationDto>()), Times.Exactly(2));
        _sender.Verify(s => s.SendDiscountNotificationAsync("alice",
            It.Is<NotificationDto>(n => n.Text.Contains("20%") && n.Text.Contains("Coat") && !n.IsRead)), Times.Once);
        _unitOfWork.Verify(u => u.SaveAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
