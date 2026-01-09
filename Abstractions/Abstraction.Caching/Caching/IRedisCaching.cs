using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Abstractions.Abstraction.Caching.Caching
{
    public interface IRedisCaching
    {
        Task<T?> GetCacheAsync<T>(string key);
        Task SetCacheAsync<T>(string key, T value, DistributedCacheEntryOptions? options = null,
        CancellationToken cancellationToken = default);
        Task RemoveCacheAsync(string key);
    }
}