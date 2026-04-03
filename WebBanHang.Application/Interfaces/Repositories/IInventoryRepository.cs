using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Repositories
{
    public interface IInventoryRepository : IGenericRepository<Inventory>
    {
        // Lấy thông tin kho theo ProductId
        Task<Inventory?> GetByProductIdAsync(Guid productId);

        // Cập nhật số lượng tồn kho
        Task UpdateStockAsync(Guid productId, int quantityChange);

        // Trừ tồn kho nguyên tử (Atomic Update) - Trả về true nếu thành công, false nếu không đủ hàng
        Task<bool> TryDeductStockAsync(Guid productId, int quantity);
    }
}
