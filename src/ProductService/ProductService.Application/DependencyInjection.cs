using Microsoft.Extensions.DependencyInjection;

namespace ProductService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Use Cases / Services
            // services.AddScoped<IProductService, ProductService>();
            
            // Validators
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            return services;
        }
    }
}
