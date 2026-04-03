using WebBanHang.Application.DTOs;
using WebBanHang.Application.DTOs.Auth;
using WebBanHang.Application.Interfaces.Caching;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Application.Interfaces.Services;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;
        private readonly IJwtService _jwtService;

        public UserService(IUnitOfWork unitOfWork, ICacheService cache, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
            _jwtService = jwtService;
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            string itemKey = $"user_profile:{id}";
            var cachedUser = await _cache.GetAsync<User>(itemKey);
            if (cachedUser != null) return cachedUser;

            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user != null)
            {
                await _cache.SetAsync(itemKey, user, TimeSpan.FromHours(1));
            }
            return user;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            string emailKey = $"user_email:{dto.Email}";
            var cachedUser = await _cache.GetAsync<User>(emailKey);
            if (cachedUser != null)
            {
                throw new InvalidOperationException("Email đã được sử dụng.");
            }

            var existingUser = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                await _cache.SetAsync(emailKey, existingUser, TimeSpan.FromHours(1));
                throw new InvalidOperationException("Email đã được sử dụng.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            await _cache.SetAsync($"user_profile:{user.Id}", user, TimeSpan.FromHours(1));
            await _cache.SetAsync(emailKey, user, TimeSpan.FromHours(1));

            return new AuthResponseDto
            {
                UserId = user.Id,
                Token = string.Empty,
                ExpiresAt = DateTime.UtcNow
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            string emailKey = $"user_email:{dto.Email}";
            var user = await _cache.GetAsync<User>(emailKey);

            if (user == null)
            {
                user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
                if (user != null)
                {
                    await _cache.SetAsync(emailKey, user, TimeSpan.FromHours(1));
                }
            }

            if (user == null)
            {
                throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");
            }

            await _cache.SetAsync($"user_profile:{user.Id}", user, TimeSpan.FromHours(1));
            await _cache.SetAsync(emailKey, user, TimeSpan.FromHours(1));

            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };
        }
    }
}
