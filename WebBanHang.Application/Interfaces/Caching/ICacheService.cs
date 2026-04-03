using System;
using System.Collections.Generic;
using System.Text;

namespace WebBanHang.Application.Interfaces.Caching
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);

        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);

        Task RemoveAsync(string key);

        Task<bool> AcquireLockAsync(string lockKey, string lockValue, TimeSpan expiration);
        Task ReleaseLockAsync(string lockKey, string lockValue);
    }
}
