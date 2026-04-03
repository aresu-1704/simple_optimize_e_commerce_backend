using WebBanHang.Application.Interfaces.Services;

namespace WebBanHang.API.Middleware
{
    public class UserValidationMiddleware
    {
        private readonly RequestDelegate _next;

        private static readonly string[] PublicPaths = new[]
        {
            "/api/auth/",
            "/swagger/"
        };

        public UserValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserService userService)
        {
            var path = context.Request.Path.Value?.ToLower() ?? string.Empty;

            if (PublicPaths.Any(p => path.Contains(p)))
            {
                await _next(context);
                return;
            }

            if (context.Items.TryGetValue("UserId", out var userIdObj) && userIdObj is Guid userId)
            {
                var user = await userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { message = "Tài khoản không hợp lệ hoặc đã bị khóa." });
                    return;
                }

                // Kiểm tra quyền Admin cho các hành động thay đổi Product
                if ((context.Request.Method == "POST" || context.Request.Method == "PUT" || context.Request.Method == "DELETE")
                    && path.StartsWith("/api/products"))
                {
                    if (user.Role != "Admin")
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(new { message = "Chỉ quản trị viên mới có quyền thực hiện hành động này." });
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}
