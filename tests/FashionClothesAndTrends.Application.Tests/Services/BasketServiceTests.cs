using System.Text.Json;
using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Domain.Entities;
using FluentAssertions;
using Moq;
using StackExchange.Redis;

namespace FashionClothesAndTrends.Application.Tests.Services;

public class BasketServiceTests
{
    private readonly Dictionary<string, string> _redis = new();
    private readonly BasketService _sut;

    public BasketServiceTests()
    {
        // A tiny in-memory stand-in for the Redis string commands the service uses.
        var database = new Mock<IDatabase>();
        database.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<Expiration>(),
                It.IsAny<ValueCondition>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync((RedisKey key, RedisValue value, Expiration _, ValueCondition _, CommandFlags _) =>
            {
                _redis[key.ToString()] = value.ToString();
                return true;
            });
        database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync((RedisKey key, CommandFlags _) =>
                _redis.TryGetValue(key.ToString(), out var value) ? new RedisValue(value) : RedisValue.Null);

        var multiplexer = new Mock<IConnectionMultiplexer>();
        multiplexer.Setup(m => m.GetDatabase(It.IsAny<int>(), It.IsAny<object?>())).Returns(database.Object);
        _sut = new BasketService(multiplexer.Object);
    }

    [Fact]
    public async Task GetBasketAsync_WhenAnotherUserUsesTheSameBasketId_ReturnsNull()
    {
        await _sut.UpdateBasketAsync("alice", new CustomerBasket("basket-1"), CancellationToken.None);

        var forBob = await _sut.GetBasketAsync("bob", "basket-1", CancellationToken.None);

        forBob.Should().BeNull();
    }

    [Fact]
    public async Task UpdateBasketAsync_StoresTheBasketUnderTheOwnersKey()
    {
        var result = await _sut.UpdateBasketAsync("alice", new CustomerBasket("basket-1"), CancellationToken.None);

        result.Should().NotBeNull();
        _redis.Should().ContainKey("basket:alice:basket-1");
        JsonSerializer.Deserialize<CustomerBasket>(_redis["basket:alice:basket-1"])!.Id.Should().Be("basket-1");
    }

    [Fact]
    public async Task UpdateBasketAsync_WithCancelledToken_DoesNotWrite()
    {
        var cancelled = new CancellationToken(canceled: true);

        var act = () => _sut.UpdateBasketAsync("user-1", new CustomerBasket("b1"), cancelled);

        await act.Should().ThrowAsync<OperationCanceledException>();
        (await _sut.GetBasketAsync("user-1", "b1", CancellationToken.None)).Should().BeNull();
    }
}
