using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Infrastructure.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserWithOrdersAsync(Guid userId)
        {
            return await _dbSet
                .Include(u => u.Orders)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetUsersCursorAsync(Guid? cursor, int limit)
        {
            var query = _dbSet.AsNoTracking().OrderBy(u => u.Id).AsQueryable();

            if (cursor.HasValue)
            {
                query = query.Where(u => u.Id.CompareTo(cursor.Value) > 0);
            }

            return await query.Take(limit).ToListAsync();
        }
    }
}
