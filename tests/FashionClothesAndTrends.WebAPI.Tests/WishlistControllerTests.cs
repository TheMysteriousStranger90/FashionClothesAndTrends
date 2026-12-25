using System.Security.Claims;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class WishlistControllerTests
{
    private readonly Mock<IWishlistService> _wishlistServiceMock;
    private readonly WishlistController _controller;

    public WishlistControllerTests()
    {
        _wishlistServiceMock = new Mock<IWishlistService>();
        _controller = new WishlistController(_wishlistServiceMock.Object);

        // Set up a mock user
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "test_user_id")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task GetWishlistsByUserId_ReturnsOkResult_WithWishlists()
    {
        // Arrange
        var userId = "test_user_id";
        var wishlists = new List<WishlistDto>
        {
            new WishlistDto { Id = Guid.NewGuid(), Name = "Wishlist 1" },
            new WishlistDto { Id = Guid.NewGuid(), Name = "Wishlist 2" }
        };
        _wishlistServiceMock.Setup(service => service.GetWishlistsByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(wishlists);

        // Act
        var result = await _controller.GetWishlistsByUserId(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedWishlists = Assert.IsType<List<WishlistDto>>(okResult.Value);
        Assert.Equal(wishlists.Count, returnedWishlists.Count);
    }

    [Fact]
    public async Task GetWishlistByName_ReturnsOkResult_WithWishlist()
    {
        // Arrange
        var userId = "test_user_id";
        var wishlist = new WishlistDto { Id = Guid.NewGuid(), Name = "Wishlist 1" };
        _wishlistServiceMock.Setup(service => service.GetWishlistByNameAsync(userId, "Wishlist 1",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(wishlist);

        // Act
        var result = await _controller.GetWishlistByName("Wishlist 1", CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedWishlist = Assert.IsType<WishlistDto>(okResult.Value);
        Assert.Equal(wishlist.Name, returnedWishlist.Name);
    }

    [Fact]
    public async Task CreateWishlist_ReturnsOkResult_WhenSuccessful()
    {
        // Arrange
        var userId = "test_user_id";
        var wishlistName = "Wishlist 1";
        _wishlistServiceMock.Setup(service => service.CreateWishlistAsync(userId, wishlistName,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WishlistDto { Id = Guid.NewGuid(), Name = wishlistName });

        // Act
        var result = await _controller.CreateWishlist(wishlistName, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkResult>(result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task DeleteWishlist_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        var wishlistId = Guid.NewGuid();
        _wishlistServiceMock.Setup(service => service.DeleteWishlistAsync(wishlistId, "test_user_id",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteWishlist(wishlistId, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task AddItemToWishlist_ReturnsOkResult_WithWishlistItem()
    {
        // Arrange
        var userId = "test_user_id";
        var wishlistId = Guid.NewGuid();
        var clothingItemId = Guid.NewGuid();
        var wishlistItem = new WishlistItemDto
        {
            Id = Guid.NewGuid(),
            ClothingItemId = clothingItemId,
            ClothingItemName = "Item 1"
        };
        _wishlistServiceMock.Setup(service => service.AddItemToWishlistAsync(userId, clothingItemId, wishlistId,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(wishlistItem);

        // Act
        var result = await _controller.AddItemToWishlist(wishlistId, clothingItemId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedWishlistItem = Assert.IsType<WishlistItemDto>(okResult.Value);
        Assert.Equal(wishlistItem.ClothingItemName, returnedWishlistItem.ClothingItemName);
    }

    [Fact]
    public async Task RemoveItemFromWishlist_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        var wishlistId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        _wishlistServiceMock.Setup(service => service.RemoveItemFromWishlistAsync(wishlistId, itemId, "test_user_id",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.RemoveItemFromWishlist(wishlistId, itemId, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }
}
