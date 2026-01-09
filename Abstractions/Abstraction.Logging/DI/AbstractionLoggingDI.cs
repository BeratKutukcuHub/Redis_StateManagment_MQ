using Abstractions.Abstraction.Logging.Extensions;
using Abstractions.Abstraction.Logging.LogService;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Abstractions.Abstraction.Logging.DI
{
    public static class AbstractionLoggingDI
    {
        public static IHostBuilder AddLoggingHost(this IHostBuilder hostBuilder)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("logging.json", optional: false, reloadOnChange: true)
                .Build();

            hostBuilder.UseSerilog((ctx, lc) =>
            {
                lc.ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext();
            });

            return hostBuilder;
        }
        public static IServiceCollection AddLoggingServices(this IServiceCollection services)
        {
            services.AddTransient<UseCorrelationIdMiddleware>();
            services.AddScoped(typeof(ILogService<>), typeof(LogService<>));
            return services;
        }
        public static IApplicationBuilder UseLoggingMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<UseCorrelationIdMiddleware>();
        }
    }
}