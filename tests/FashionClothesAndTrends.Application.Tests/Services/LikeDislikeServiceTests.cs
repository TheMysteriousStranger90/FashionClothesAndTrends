using System.Linq.Expressions;
using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Exceptions;
using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Entities;
using FluentAssertions;
using Moq;

namespace FashionClothesAndTrends.Application.Tests.Services;

public class LikeDislikeServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly LikeDislikeService _sut;

    public LikeDislikeServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _sut = new LikeDislikeService(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    private void SetupStoredReactions(params LikeDislike[] reactions)
    {
        // Evaluate the service's own predicate against an in-memory list, so the test checks the scoping.
        _unitOfWorkMock
            .Setup(u => u.LikeDislikeRepository.GetByConditionAsync(It.IsAny<Expression<Func<LikeDislike, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<LikeDislike, bool>> predicate, CancellationToken _) =>
                reactions.AsQueryable().FirstOrDefault(predicate));
    }

    [Fact]
    public async Task AddLikeDislikeAsync_WhenDtoIsNull_ShouldThrowArgumentNullException()
    {
        // Act
        Func<Task> act = async () => await _sut.AddLikeDislikeAsync(null!, "user-1", CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task AddLikeDislikeAsync_WhenBodyNamesAnotherUser_StoresTheCaller()
    {
        // Arrange
        LikeDislike? saved = null;
        _unitOfWorkMock.Setup(u => u.LikeDislikeRepository.AddLikeToCommentAsync(It.IsAny<LikeDislike>()))
            .Callback<LikeDislike>(l => saved = l).Returns(Task.CompletedTask);
        var dto = new LikeDislikeDto { IsLike = true, CommentId = Guid.NewGuid(), UserId = "victim" };

        // Act
        await _sut.AddLikeDislikeAsync(dto, "caller", CancellationToken.None);

        // Assert
        saved!.UserId.Should().Be("caller");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AddLikeDislikeAsync_WhenTheCallerAlreadyReacted_KeepsOneReactionWithTheLatestChoice(bool isLike)
    {
        // Arrange
        var stored = new LikeDislike { Id = Guid.NewGuid(), IsLike = true, CommentId = Guid.NewGuid(), UserId = "user-1" };
        SetupStoredReactions(stored);

        // Act
        await _sut.AddLikeDislikeAsync(new LikeDislikeDto { IsLike = isLike, CommentId = stored.CommentId }, "user-1",
            CancellationToken.None);

        // Assert
        stored.IsLike.Should().Be(isLike);
        _unitOfWorkMock.Verify(u => u.LikeDislikeRepository.AddLikeToCommentAsync(It.IsAny<LikeDislike>()),
            Times.Never);
    }

    [Fact]
    public async Task AddLikeDislikeAsync_WhenSomeoneElseReacted_AddsTheCallersOwn()
    {
        // Arrange
        var stored = new LikeDislike { Id = Guid.NewGuid(), IsLike = true, CommentId = Guid.NewGuid(), UserId = "other" };
        SetupStoredReactions(stored);

        // Act
        await _sut.AddLikeDislikeAsync(new LikeDislikeDto { IsLike = true, CommentId = stored.CommentId }, "user-1",
            CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(u => u.LikeDislikeRepository.AddLikeToCommentAsync(
            It.Is<LikeDislike>(reaction => reaction.UserId == "user-1")), Times.Once);
    }

    [Fact]
    public async Task RemoveLikeDislikeAsync_WhenCallerOwnsIt_ShouldDeleteAndSave()
    {
        // Arrange
        var entity = new LikeDislike { Id = Guid.NewGuid(), IsLike = true, CommentId = Guid.NewGuid(), UserId = "user-1" };
        SetupStoredReactions(entity);
        _unitOfWorkMock.Setup(u => u.SaveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        // Act
        await _sut.RemoveLikeDislikeAsync(entity.Id, "user-1", CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(u => u.LikeDislikeRepository.Delete(entity), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoveLikeDislikeAsync_WhenItBelongsToAnotherUser_ThrowsNotFoundAndKeepsIt()
    {
        // Arrange
        var entity = new LikeDislike { Id = Guid.NewGuid(), IsLike = true, CommentId = Guid.NewGuid(), UserId = "owner" };
        SetupStoredReactions(entity);

        // Act
        Func<Task> act = async () => await _sut.RemoveLikeDislikeAsync(entity.Id, "intruder", CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
        _unitOfWorkMock.Verify(u => u.LikeDislikeRepository.Delete(It.IsAny<LikeDislike>()), Times.Never);
    }

    [Fact]
    public async Task RemoveLikeDislikeAsync_WhenEntityNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        SetupStoredReactions();

        // Act
        Func<Task> act = async () => await _sut.RemoveLikeDislikeAsync(Guid.NewGuid(), "user-1",
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Like/Dislike not found*");
    }

    [Fact]
    public async Task GetLikesDislikesByCommentIdAsync_WhenDataExists_ShouldReturnMappedDtos()
    {
        // Arrange
        var commentId = Guid.NewGuid();
        var entities = new List<LikeDislike>
        {
            new() { IsLike = true, CommentId = commentId, UserId = "user-1" },
            new() { IsLike = false, CommentId = commentId, UserId = "user-2" }
        };
        var dtos = entities.Select(e => new LikeDislikeDto { IsLike = e.IsLike, CommentId = e.CommentId }).ToList();

        _unitOfWorkMock.Setup(u => u.LikeDislikeRepository.GetLikesDislikesByCommentIdAsync(commentId,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(entities);
        _mapperMock.Setup(m => m.Map<IEnumerable<LikeDislikeDto>>(entities)).Returns(dtos);

        // Act
        var result = await _sut.GetLikesDislikesByCommentIdAsync(commentId, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task CountLikesAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var commentId = Guid.NewGuid();
        _unitOfWorkMock.Setup(u => u.LikeDislikeRepository.CountLikesAsync(commentId,
            It.IsAny<CancellationToken>())).ReturnsAsync(5);

        // Act
        var result = await _sut.CountLikesAsync(commentId, CancellationToken.None);

        // Assert
        result.Should().Be(5);
    }

    [Fact]
    public async Task CountDislikesAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var commentId = Guid.NewGuid();
        _unitOfWorkMock.Setup(u => u.LikeDislikeRepository.CountDislikesAsync(commentId,
            It.IsAny<CancellationToken>())).ReturnsAsync(3);

        // Act
        var result = await _sut.CountDislikesAsync(commentId, CancellationToken.None);

        // Assert
        result.Should().Be(3);
    }
}
