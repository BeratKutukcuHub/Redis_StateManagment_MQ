using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MailNotificationService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Email Service
            // services.AddScoped<IEmailSender, SmtpEmailSender>();
            
            // Message Queue (RabbitMQ, Azure Service Bus, etc.)
            // services.AddMassTransit(x => ...);
            
            // Template Engine
            // services.AddScoped<ITemplateEngine, RazorTemplateEngine>();
            
            return services;
        }
    }
}
