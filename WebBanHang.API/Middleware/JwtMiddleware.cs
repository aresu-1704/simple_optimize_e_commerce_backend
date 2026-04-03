using WebBanHang.Application.Interfaces.Services;

namespace WebBanHang.API.Middleware
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IJwtService jwtService)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                var userId = jwtService.ValidateToken(token);
                if (userId != null)
                {
                    // Lưu UserId vào Items để các middleware sau hoặc Controller sử dụng
                    context.Items["UserId"] = userId.Value;
                }
            }

            await _next(context);
        }
    }
}
