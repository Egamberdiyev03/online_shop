using Application.Interfaces.RedisCache;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Services.RedisCacheServices
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<RedisCacheService> _log;

        public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> log)
        {
            _cache = cache;
            _log = log;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var json = await _cache.GetStringAsync(key);
                return json == null ? default : JsonSerializer.Deserialize<T>(json);
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Redis o'qishda xato: {Key}", key);
                return default;
            }
        }

        public async Task RemoveAsync(string key)
        {
            try { await _cache.RemoveAsync(key); }
            catch (Exception ex) { _log.LogWarning(ex, "Redis o'chirishda xato: {Key}", key); }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
        {
            try
            {
                await _cache.SetStringAsync(key, JsonSerializer.Serialize(value),
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl });
            }
            catch (Exception ex) { _log.LogWarning(ex, "Redis yozishda xato: {Key}", key); }
        }
    }
}
