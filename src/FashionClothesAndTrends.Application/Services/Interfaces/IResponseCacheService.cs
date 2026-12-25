namespace FashionClothesAndTrends.Application.Services.Interfaces;

public interface IResponseCacheService
{
    Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive, CancellationToken cancellationToken);
    Task<string?> GetCachedResponse(string cacheKey, CancellationToken cancellationToken);
}
