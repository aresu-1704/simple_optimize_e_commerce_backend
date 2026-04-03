using WebBanHang.Application.DTOs;
using WebBanHang.Application.DTOs.Auth;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<User?> GetUserByIdAsync(Guid id);
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
