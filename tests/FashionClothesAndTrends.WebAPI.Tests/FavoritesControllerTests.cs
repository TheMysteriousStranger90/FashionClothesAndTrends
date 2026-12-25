using System.Security.Claims;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class FavoritesControllerTests
{
    private readonly Mock<IFavoriteItemService> _favoriteItemServiceMock;
    private readonly FavoritesController _controller;

    public FavoritesControllerTests()
    {
        _favoriteItemServiceMock = new Mock<IFavoriteItemService>();
        _controller = new FavoritesController(_favoriteItemServiceMock.Object);

        // Mocking the User in the controller context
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
    public async Task AddFavorite_ReturnsOkResult_WhenSuccessful()
    {
        // Arrange
        var clothingItemId = Guid.NewGuid();

        // Act
        var result = await _controller.AddFavorite(clothingItemId, CancellationToken.None);

        // Assert
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task RemoveFavorite_ReturnsNoContentResult_WhenSuccessful()
    {
        // Arrange
        var clothingItemId = Guid.NewGuid();

        // Act
        var result = await _controller.RemoveFavorite(clothingItemId, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetFavoritesByUserId_ReturnsOkResult_WithFavoriteItems()
    {
        // Arrange
        var favoriteItems = new List<FavoriteItemDto>
        {
            new FavoriteItemDto { UserDtoId = "test_user_id", ClothingItemDtoId = Guid.NewGuid() },
            new FavoriteItemDto { UserDtoId = "test_user_id", ClothingItemDtoId = Guid.NewGuid() }
        };
        _favoriteItemServiceMock.Setup(service => service.GetFavoritesByUserIdAsync("test_user_id",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(favoriteItems);

        // Act
        var result = await _controller.GetFavoritesByUserId(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedFavoriteItems = Assert.IsType<List<FavoriteItemDto>>(okResult.Value);
        Assert.Equal(favoriteItems.Count, returnedFavoriteItems.Count);
    }

    [Fact]
    public async Task IsFavorite_ReturnsOkResult_WithIsFavorite()
    {
        // Arrange
        var clothingItemId = Guid.NewGuid();
        _favoriteItemServiceMock.Setup(service => service.IsFavoriteAsync(clothingItemId, "test_user_id",
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.IsFavorite(clothingItemId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var isFavorite = Assert.IsType<bool>(okResult.Value);
        Assert.True(isFavorite);
    }
}
