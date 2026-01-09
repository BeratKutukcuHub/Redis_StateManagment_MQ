using Abstractions.Abstraction.Caching.Caching;
using Microsoft.Extensions.DependencyInjection;

namespace Abstractions.Abstraction.Caching.DI
{
    public static class AbstractionCachingDI
    {
        public static IServiceCollection AddCachingServices(this IServiceCollection services, string redisConnectionString)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
            });
            
            services.AddScoped<IRedisCaching, RedisCaching>();
            
            return services;
        }
    }
}