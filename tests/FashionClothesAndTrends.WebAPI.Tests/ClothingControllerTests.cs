using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Specifications;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class ClothingControllerTests
{
    private readonly Mock<IClothingItemService> _mockClothingItemService;
    private readonly ClothingController _controller;

    public ClothingControllerTests()
    {
        _mockClothingItemService = new Mock<IClothingItemService>();
        _controller = new ClothingController(_mockClothingItemService.Object);
    }

    [Fact]
    public async Task GetClothingItem_ReturnsOkResult_WhenItemExists()
    {
        // Arrange
        var clothingItemId = Guid.NewGuid();
        var clothingItemDto = new ClothingItemDto { Id = clothingItemId, Name = "Test Item" };
        _mockClothingItemService.Setup(service => service.GetClothingItemById(clothingItemId,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(clothingItemDto);

        // Act
        var result = await _controller.GetClothingItem(clothingItemId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnValue = Assert.IsType<ClothingItemDto>(okResult.Value);
        Assert.Equal(clothingItemId, returnValue.Id);
    }

    [Fact]
    public async Task GetClothingItems_ReturnsOkResult_WhenItemsExist()
    {
        // Arrange
        var clothingSpecParams = new ClothingSpecParams();
        var clothingItems = new Pagination<ClothingItemDto>(1, 10, 1,
            new List<ClothingItemDto> { new ClothingItemDto { Id = Guid.NewGuid(), Name = "Test Item" } });
        _mockClothingItemService.Setup(service => service.GetClothingItems(clothingSpecParams,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(clothingItems);

        // Act
        var result = await _controller.GetClothingItems(clothingSpecParams, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnValue = Assert.IsType<Pagination<ClothingItemDto>>(okResult.Value);
        Assert.Single(returnValue.Data);
    }

    [Fact]
    public async Task GetClothingBrandS_ReturnsOkResult_WhenBrandsExist()
    {
        // Arrange
        var clothingBrandDtos = new List<ClothingBrandDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Test Brand" }
        };

        _mockClothingItemService.Setup(service => service.GetClothingBrands(It.IsAny<CancellationToken>()))
            .ReturnsAsync(clothingBrandDtos);

        // Act
        var result = await _controller.GetClothingBrandS(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnValue = Assert.IsType<List<ClothingBrandDto>>(okResult.Value);
        Assert.Single(returnValue);
        Assert.Equal(clothingBrandDtos[0].Name, returnValue[0].Name);
    }

    [Fact]
    public async Task GetClothingItems_PassesTheRequestTokenToTheService()
    {
        using var request = new CancellationTokenSource();
        var clothingSpecParams = new ClothingSpecParams();

        await _controller.GetClothingItems(clothingSpecParams, request.Token);

        _mockClothingItemService.Verify(service => service.GetClothingItems(clothingSpecParams, request.Token),
            Times.Once);
    }
}
