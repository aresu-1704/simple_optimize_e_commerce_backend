using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebBanHang.Application.DTOs;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<CursorPagedResultDto<Order>> GetOrdersCursorAsync(Guid? cursorId, DateTime? cursorDate, int limit);
        
        // Pass idempotencyKey string from Client or Header
        Task<Order?> CreateOrderAsync(Order order, string idempotencyKey);
    }
}
