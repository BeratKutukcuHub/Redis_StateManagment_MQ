using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace OrderService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            // services.AddDbContext<OrderDbContext>(options => ...);
            
            // Repositories
            // services.AddScoped<IOrderRepository, OrderRepository>();
            
            // External Services
            // services.AddHttpClient<IPaymentClient, PaymentClient>();
            
            return services;
        }
    }
}
