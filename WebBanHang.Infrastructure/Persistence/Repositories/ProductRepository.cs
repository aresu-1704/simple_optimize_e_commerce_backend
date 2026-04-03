using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.DTOs;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<Product?> GetProductWithInventoryAsync(Guid productId)
        {
            return await _dbSet
                .Include(p => p.Inventory)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }

        public async Task<IEnumerable<Product>> GetByPriceRangeAsync(decimal min, decimal max)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p => p.Price >= min && p.Price <= max)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductSummaryDto>> GetSummariesAsync()
        {
            return await _dbSet.AsNoTracking()
                .Select(p => new ProductSummaryDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductSummaryDto>> GetSummariesCursorAsync(Guid? cursor, int limit)
        {
            var query = _dbSet.AsNoTracking().OrderBy(p => p.Id).AsQueryable();

            if (cursor.HasValue)
            {
                query = query.Where(p => p.Id.CompareTo(cursor.Value) > 0);
            }

            return await query
                .Take(limit)
                .Select(p => new ProductSummaryDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                })
                .ToListAsync();
        }
    }
}
