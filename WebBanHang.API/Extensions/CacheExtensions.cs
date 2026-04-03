using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using WebBanHang.Application.Interfaces.Caching;
using WebBanHang.Infrastructure.Caching;

namespace WebBanHang.API.Extensions;

public static class CacheExtensions
{
    public static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Redis Connection Multiplexer for distributed locking
        var redisConnectionString = configuration.GetConnectionString("Redis");
        services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString!));

        // Redis Cache
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
            options.InstanceName = "WebBanHang_";
        });

        // Cache Service
        services.AddScoped<ICacheService, CacheService>();

        return services;
    }
}
