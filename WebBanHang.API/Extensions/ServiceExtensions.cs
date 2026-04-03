using Microsoft.Extensions.DependencyInjection;
using WebBanHang.Application.Interfaces.Caching;
using WebBanHang.Application.Interfaces.Services;
using WebBanHang.Application.Services;
using WebBanHang.Infrastructure.Caching;
using WebBanHang.Infrastructure.Services;

namespace WebBanHang.API.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // Services
        services.AddSingleton<IJwtService, JwtService>();
        services.AddSingleton<IBloomFilterService, RedisBloomFilter>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
