using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using WebBanHang.Application.DTOs;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetProductWithInventoryAsync(Guid productId);

        Task<IEnumerable<Product>> GetByPriceRangeAsync(decimal min, decimal max);

        Task<IEnumerable<ProductSummaryDto>> GetSummariesAsync();
        Task<IEnumerable<ProductSummaryDto>> GetSummariesCursorAsync(Guid? cursor, int limit);
    }
}
