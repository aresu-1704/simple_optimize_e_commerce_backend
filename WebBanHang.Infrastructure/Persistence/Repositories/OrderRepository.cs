using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        public async Task<Order?> GetOrderWithItemsAsync(Guid orderId)
        {
            return await _dbSet
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersCursorAsync(Guid? cursorId, DateTime? cursorDate, int limit)
        {
            var query = _dbSet.AsNoTracking().OrderBy(o => o.CreatedAt).ThenBy(o => o.Id).AsQueryable();

            if (cursorDate.HasValue && cursorId.HasValue)
            {
                query = query.Where(o => o.CreatedAt > cursorDate.Value || (o.CreatedAt == cursorDate.Value && o.Id.CompareTo(cursorId.Value) > 0));
            }

            return await query.Take(limit).ToListAsync();
        }
    }
}
