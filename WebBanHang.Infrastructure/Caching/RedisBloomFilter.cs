using StackExchange.Redis;
using System;
using System.Threading.Tasks;
using WebBanHang.Application.Interfaces.Caching;

namespace WebBanHang.Infrastructure.Caching
{
    public class RedisBloomFilter : IBloomFilterService
    {
        private readonly IDatabase _db;
        private const string BloomFilterKey = "product_exists_bloom";
        private const long BitSize = 1048576;
        private readonly int[] _hashSeeds = { 17, 31, 61 };

        public RedisBloomFilter(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task AddAsync(Guid id)
        {
            var offsets = GetOffsets(id);
            var tasks = new Task[offsets.Length];
            for (int i = 0; i < offsets.Length; i++)
            {
                tasks[i] = _db.StringSetBitAsync(BloomFilterKey, offsets[i], true);
            }
            await Task.WhenAll(tasks);
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            var offsets = GetOffsets(id);
            foreach (var offset in offsets)
            {
                if (!await _db.StringGetBitAsync(BloomFilterKey, offset))
                {
                    return false;
                }
            }
            return true;
        }

        private long[] GetOffsets(Guid id)
        {
            byte[] bytes = id.ToByteArray();
            long[] offsets = new long[_hashSeeds.Length];

            for (int i = 0; i < _hashSeeds.Length; i++)
            {
                long hash = 0;
                foreach (byte b in bytes)
                {
                    hash = (hash * _hashSeeds[i]) + b;
                }
                offsets[i] = Math.Abs(hash % BitSize);
            }

            return offsets;
        }
    }
}
