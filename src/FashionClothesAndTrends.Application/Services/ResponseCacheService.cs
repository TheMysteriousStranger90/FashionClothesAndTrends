using System.Text.Json;
using FashionClothesAndTrends.Application.Services.Interfaces;
using StackExchange.Redis;

namespace FashionClothesAndTrends.Application.Services;

public class ResponseCacheService : IResponseCacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IDatabase _database;

    public ResponseCacheService(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive,
        CancellationToken cancellationToken)
    {
        if (response == null) return;

        var serialisedResponse = JsonSerializer.Serialize(response, SerializerOptions);

        cancellationToken.ThrowIfCancellationRequested();
        await _database.StringSetAsync(cacheKey, serialisedResponse, timeToLive);
    }

    public async Task<string?> GetCachedResponse(string cacheKey, CancellationToken cancellationToken)
    {
        var cachedResponse = await _database.StringGetAsync(cacheKey).WaitAsync(cancellationToken);

        if (cachedResponse.IsNullOrEmpty) return null;

        return cachedResponse;
    }
}
