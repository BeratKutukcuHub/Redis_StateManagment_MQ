using Microsoft.Extensions.DependencyInjection;

namespace MailNotificationService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Use Cases / Services
            // services.AddScoped<ISendEmailUseCase, SendEmailUseCase>();
            
            // Validators
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            return services;
        }
    }
}
