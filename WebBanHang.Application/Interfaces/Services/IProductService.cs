using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.DTOs;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Services
{
    public interface IProductService
    {
        // Task<IEnumerable<ProductSummaryDto>> GetAllAsync();
        Task<CursorPagedResultDto<ProductSummaryDto>> GetSummariesCursorAsync(Guid? cursor, int limit);
        Task<Product?> GetByIdAsync(Guid id);
        Task CreateProductAsync(Product product, int initialStock);
    }
}
