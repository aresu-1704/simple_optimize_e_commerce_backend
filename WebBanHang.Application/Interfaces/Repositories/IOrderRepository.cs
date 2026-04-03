using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        // Lấy đơn hàng kèm các Item bên trong
        Task<Order?> GetOrderWithItemsAsync(Guid orderId);

        // Lấy lịch sử đơn hàng của một User
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid userId);

        Task<IEnumerable<Order>> GetOrdersCursorAsync(Guid? cursorId, DateTime? cursorDate, int limit);
    }
}
