using Microsoft.Extensions.DependencyInjection;

namespace IdentityService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Use Cases / Services
            // services.AddScoped<IAuthService, AuthService>();
            // services.AddScoped<ITokenService, TokenService>();
            
            // Validators
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            return services;
        }
    }
}
