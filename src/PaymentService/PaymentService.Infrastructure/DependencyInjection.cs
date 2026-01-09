using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PaymentService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            // services.AddDbContext<PaymentDbContext>(options => ...);
            
            // Repositories
            // services.AddScoped<IPaymentRepository, PaymentRepository>();
            
            // External Services
            // services.AddHttpClient<IPaymentGateway, StripePaymentGateway>();
            
            return services;
        }
    }
}
