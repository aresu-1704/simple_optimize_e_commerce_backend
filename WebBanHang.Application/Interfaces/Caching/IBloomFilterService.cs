using System;
using System.Threading.Tasks;

namespace WebBanHang.Application.Interfaces.Caching
{
    public interface IBloomFilterService
    {
        Task AddAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}
