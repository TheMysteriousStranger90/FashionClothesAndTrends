using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FashionClothesAndTrends.WebAPI.Tests;

public class LikesControllerTests
{
    private readonly Mock<ILikeDislikeService> _likeDislikeServiceMock;
    private readonly LikesController _controller;

    public LikesControllerTests()
    {
        _likeDislikeServiceMock = new Mock<ILikeDislikeService>();
        _controller = new LikesController(_likeDislikeServiceMock.Object).WithUser("user-1");
    }

    [Fact]
    public async Task AddLikeDislike_ReturnsOkResult_WhenSuccessful()
    {
        // Arrange
        var likeDislikeDto = new LikeDislikeDto { IsLike = true, CommentId = Guid.NewGuid(), UserId = "test_user" };

        // Act
        var result = await _controller.AddLikeDislike(likeDislikeDto, CancellationToken.None);

        // Assert
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task RemoveLikeDislike_ReturnsNoContentResult_WhenSuccessful()
    {
        // Arrange
        var likeDislikeId = Guid.NewGuid();

        // Act
        var result = await _controller.RemoveLikeDislike(likeDislikeId, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetLikesDislikesByUserId_ReturnsOkResult_WithLikesDislikes()
    {
        // Arrange
        var userId = "test_user";
        var likesDislikes = new List<LikeDislikeDto>
        {
            new LikeDislikeDto { IsLike = true, CommentId = Guid.NewGuid(), UserId = userId },
            new LikeDislikeDto { IsLike = false, CommentId = Guid.NewGuid(), UserId = userId }
        };
        _likeDislikeServiceMock.Setup(service => service.GetLikesDislikesByUserIdAsync(userId,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(likesDislikes);

        // Act
        var result = await _controller.GetLikesDislikesByUserId(userId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedLikesDislikes = Assert.IsType<List<LikeDislikeDto>>(okResult.Value);
        Assert.Equal(likesDislikes.Count, returnedLikesDislikes.Count);
    }

    [Fact]
    public async Task GetLikesDislikesByCommentId_ReturnsOkResult_WithLikesDislikes()
    {
        // Arrange
        var commentId = Guid.NewGuid();
        var likesDislikes = new List<LikeDislikeDto>
        {
            new LikeDislikeDto { IsLike = true, CommentId = commentId, UserId = "test_user" },
            new LikeDislikeDto { IsLike = false, CommentId = commentId, UserId = "test_user" }
        };
        _likeDislikeServiceMock.Setup(service => service.GetLikesDislikesByCommentIdAsync(commentId,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(likesDislikes);

        // Act
        var result = await _controller.GetLikesDislikesByCommentId(commentId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedLikesDislikes = Assert.IsType<List<LikeDislikeDto>>(okResult.Value);
        Assert.Equal(likesDislikes.Count, returnedLikesDislikes.Count);
    }

    [Fact]
    public async Task RemoveLikeDislike_PassesTheCallerFromTheToken()
    {
        var likeId = Guid.NewGuid();

        await _controller.RemoveLikeDislike(likeId, CancellationToken.None);

        _likeDislikeServiceMock.Verify(s => s.RemoveLikeDislikeAsync(likeId, "user-1",
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
