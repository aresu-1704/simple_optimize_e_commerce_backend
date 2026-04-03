using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        Guid? ValidateToken(string token);
    }
}
