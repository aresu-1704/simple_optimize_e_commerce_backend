using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        // Tìm user theo Email
        Task<User?> GetByEmailAsync(string email);

        // Lấy user kèm danh sách đơn hàng
        Task<User?> GetUserWithOrdersAsync(Guid userId);

        // Kiểm tra email đã tồn tại chưa
        Task<bool> IsEmailExistsAsync(string email);

    }
}
