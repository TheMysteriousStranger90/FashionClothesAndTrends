using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class RatingControllerTests
{
    private readonly Mock<IRatingService> _ratingServiceMock;
    private readonly RatingController _controller;

    public RatingControllerTests()
    {
        _ratingServiceMock = new Mock<IRatingService>();
        _controller = new RatingController(_ratingServiceMock.Object);
    }

    [Fact]
    public async Task AddRating_ReturnsOkResult_WhenSuccessful()
    {
        // Arrange
        var ratingDto = new RatingDto
            { ClothingItemId = Guid.NewGuid(), Score = 5, UserId = "test_user", Username = "test_user123" };

        // Act
        var result = await _controller.AddRating(ratingDto);

        // Assert
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task GetAverageRating_ReturnsOkResult_WithAverageRating()
    {
        // Arrange
        var clothingItemId = Guid.NewGuid();
        var averageRating = 4.5;
        _ratingServiceMock.Setup(service => service.GetAverageRatingAsync(clothingItemId))
            .ReturnsAsync(averageRating);

        // Act
        var result = await _controller.GetAverageRating(clothingItemId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedAverageRating = Assert.IsType<double>(okResult.Value);
        Assert.Equal(averageRating, returnedAverageRating);
    }

}
