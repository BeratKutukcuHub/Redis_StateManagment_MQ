using Microsoft.Extensions.DependencyInjection;

namespace OrderService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Use Cases / Services
            // services.AddScoped<ICreateOrderUseCase, CreateOrderUseCase>();
            
            // Validators
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            // MediatR (CQRS için)
            // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            
            return services;
        }
    }
}
