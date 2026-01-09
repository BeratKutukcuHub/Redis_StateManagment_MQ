using Microsoft.Extensions.DependencyInjection;

namespace PaymentService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Use Cases / Services
            // services.AddScoped<IProcessPaymentUseCase, ProcessPaymentUseCase>();
            
            // Validators
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            return services;
        }
    }
}
