using System;
using System.Collections.Generic;
using System.Text;

namespace WebBanHang.Infrastructure.Caching
{
    using Microsoft.Extensions.Caching.Distributed;
    using System.Text.Json;
    using WebBanHang.Application.Interfaces.Caching;
    using StackExchange.Redis;

    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly IDatabase _db;

        public CacheService(IDistributedCache cache, IConnectionMultiplexer redis)
        {
            _cache = cache;
            _db = redis.GetDatabase();
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var cachedData = await _cache.GetStringAsync(key);
            if (cachedData == null) return default;

            return JsonSerializer.Deserialize<T>(cachedData);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
            };

            var jsonData = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(key, jsonData, options);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key);
        }

        public async Task<bool> AcquireLockAsync(string lockKey, string lockValue, TimeSpan expiration)
        {
            return await _db.StringSetAsync(lockKey, lockValue, expiration, When.NotExists);
        }

        public async Task ReleaseLockAsync(string lockKey, string lockValue)
        {
            var script = @"
                if redis.call('get', KEYS[1]) == ARGV[1] then
                    return redis.call('del', KEYS[1])
                else
                    return 0
                end";

            await _db.ScriptEvaluateAsync(script, new RedisKey[] { lockKey }, new RedisValue[] { lockValue });
        }
    }
}
