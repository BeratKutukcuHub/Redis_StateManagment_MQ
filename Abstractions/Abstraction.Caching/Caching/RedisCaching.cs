using System.Text.Json;
using System.Text.Json.Serialization;
using Abstractions.Abstraction.Logging.LogService;
using Abstractions.Abstraction.Logging.Provider;
using Microsoft.Extensions.Caching.Distributed;

namespace Abstractions.Abstraction.Caching.Caching
{
    public class RedisCaching : IRedisCaching
    {
        private readonly IDistributedCache _redis;
        private readonly ILogService<RedisCaching> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public RedisCaching(IDistributedCache redis, ILogService<RedisCaching> logger)
        {
            _redis = redis;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }
        public async Task<T?> GetCacheAsync<T>(string key)
        {
            var values = await _redis.GetStringAsync(key);
            if (values is null)
            {
                _logger.Warning("There is no cache data", new LogContent<string>
                {
                    Action = "GetCacheAsync",
                    Data = null,
                    Errors = new Dictionary<string, string> { { "Key", $"{key} not found" } }
                });
                return default;
            }
            return JsonSerializer.Deserialize<T>(values, _jsonOptions);
        }
        public async Task RemoveCacheAsync(string key)
        {
            await _redis.RemoveAsync(key);
        }
        public async Task SetCacheAsync<T>(string key, T value, DistributedCacheEntryOptions? options = null,
        CancellationToken cancellationToken = default)
        {
            if (options is null) options = new DistributedCacheEntryOptions()
            {
                AbsoluteExpiration = DateTime.UtcNow.AddMinutes(1),
                SlidingExpiration = TimeSpan.FromMinutes(1)
            };
            await _redis.SetStringAsync(key, JsonSerializer.Serialize(value, _jsonOptions), options, cancellationToken);
        }
    }
}