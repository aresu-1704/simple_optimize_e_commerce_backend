using Microsoft.Extensions.DependencyInjection;

namespace WebBanHang.API.Extensions
{
    public static class SwaggerExtension
    {
        public static void AddSwaggerExtension(this IServiceCollection services)
        {
            services.AddSwaggerGen();
        }
    }
}
