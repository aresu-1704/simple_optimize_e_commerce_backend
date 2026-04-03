using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang.Infrastructure.Persistence.Repositories
{
    public class InventoryRepository : GenericRepository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(AppDbContext context) : base(context) { }

        public async Task<Inventory?> GetByProductIdAsync(Guid productId)
        {
            return await _dbSet.FirstOrDefaultAsync(i => i.ProductId == productId);
        }

        public async Task UpdateStockAsync(Guid productId, int quantityChange)
        {
            var inventory = await _dbSet.FindAsync(productId);
            if (inventory != null)
            {
                inventory.Stock += quantityChange;
            }
        }

        public async Task<bool> TryDeductStockAsync(Guid productId, int quantity)
        {
            int affectedRows = await _dbSet
                .Where(i => i.ProductId == productId && i.Stock >= quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(i => i.Stock, i => i.Stock - quantity));

            return affectedRows > 0;
        }
    }
}
