using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;

namespace WebBanHang.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // Lazy initialization các repository
        public IProductRepository Products { get; }
        public IOrderRepository Orders { get; }
        public IInventoryRepository Inventories { get; }
        public IUserRepository Users { get; }

        public UnitOfWork(
            AppDbContext context,
            IProductRepository products,
            IOrderRepository orders,
            IInventoryRepository inventories,
            IUserRepository users)
        {
            _context = context;
            Products = products;
            Orders = orders;
            Inventories = inventories;
            Users = users;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync()
        {
            await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_context.Database.CurrentTransaction != null)
            {
                await _context.Database.CurrentTransaction.CommitAsync();
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_context.Database.CurrentTransaction != null)
            {
                await _context.Database.CurrentTransaction.RollbackAsync();
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
