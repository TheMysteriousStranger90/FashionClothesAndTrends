using System.Security.Claims;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class CommentsControllerTests
{
    private readonly Mock<ICommentService> _commentServiceMock;
    private readonly CommentsController _controller;

    public CommentsControllerTests()
    {
        _commentServiceMock = new Mock<ICommentService>();
        _controller = new CommentsController(_commentServiceMock.Object).WithUser("user-1");
    }

    [Fact]
    public async Task AddComment_ReturnsOkResult_WhenSuccessful()
    {
        // Arrange
        var commentDto = new CommentDto { Id = Guid.NewGuid(), Text = "Test comment", UserId = "test_user" };

        // Act
        var result = await _controller.AddComment(commentDto, CancellationToken.None);

        // Assert
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task GetCommentsForClothingItem_ReturnsOkResult_WithComments()
    {
        // Arrange
        var clothingItemId = Guid.NewGuid();
        var comments = new List<CommentDto>
        {
            new CommentDto { Id = Guid.NewGuid(), Text = "Test comment 1", UserId = "test_user" },
            new CommentDto { Id = Guid.NewGuid(), Text = "Test comment 2", UserId = "test_user" }
        };
        _commentServiceMock.Setup(service => service.GetCommentsForClothingItemAsync(clothingItemId,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(comments);

        // Act
        var result = await _controller.GetCommentsForClothingItem(clothingItemId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedComments = Assert.IsType<List<CommentDto>>(okResult.Value);
        Assert.Equal(comments.Count, returnedComments.Count);
    }

    [Fact]
    public async Task GetCommentsByUserId_ReturnsOkResult_WithComments()
    {
        // Arrange
        var userId = "test_user";
        var comments = new List<CommentDto>
        {
            new CommentDto { Id = Guid.NewGuid(), Text = "Test comment 1", UserId = userId },
            new CommentDto { Id = Guid.NewGuid(), Text = "Test comment 2", UserId = userId }
        };
        _commentServiceMock.Setup(service => service.GetCommentsByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comments);

        // Act
        var result = await _controller.GetCommentsByUserId(userId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedComments = Assert.IsType<List<CommentDto>>(okResult.Value);
        Assert.Equal(comments.Count, returnedComments.Count);
    }

    [Fact]
    public async Task AddComment_PassesTheCallerFromTheToken()
    {
        var dto = new CommentDto { Text = "Nice", UserId = "someone-else" };

        await _controller.AddComment(dto, CancellationToken.None);

        _commentServiceMock.Verify(s => s.AddCommentAsync(dto, "user-1", It.IsAny<CancellationToken>()), Times.Once);
    }
}
