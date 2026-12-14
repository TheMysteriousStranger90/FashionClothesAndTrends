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

    public async Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive)
    {
        if (response == null) return;

        var serialisedResponse = JsonSerializer.Serialize(response, SerializerOptions);

        await _database.StringSetAsync(cacheKey, serialisedResponse, timeToLive);
    }

    public async Task<string?> GetCachedResponse(string cacheKey)
    {
        var cachedResponse = await _database.StringGetAsync(cacheKey);

        if (cachedResponse.IsNullOrEmpty) return null;

        return cachedResponse;
    }
}
