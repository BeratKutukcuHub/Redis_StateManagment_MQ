using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            // services.AddDbContext<IdentityDbContext>(options => ...);
            
            // Repositories
            // services.AddScoped<IUserRepository, UserRepository>();
            
            // JWT Authentication
            // services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)...
            
            // Identity
            // services.AddIdentity<ApplicationUser, IdentityRole>()...
            
            return services;
        }
    }
}
