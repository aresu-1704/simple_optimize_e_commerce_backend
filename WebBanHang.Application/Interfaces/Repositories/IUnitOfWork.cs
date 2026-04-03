using System;
using System.Collections.Generic;
using System.Text;

namespace WebBanHang.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        IInventoryRepository Inventories { get; }
        IUserRepository Users { get; }

        // Lưu toàn bộ thay đổi vào Database (Transaction)
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // Transaction Management
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
