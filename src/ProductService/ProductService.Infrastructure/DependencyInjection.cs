using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ProductService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            // services.AddDbContext<ProductDbContext>(options => ...);
            
            // Repositories
            // services.AddScoped<IProductRepository, ProductRepository>();
            
            // Caching
            // services.AddStackExchangeRedisCache(options => ...);
            
            return services;
        }
    }
}
