using Abstractions.Abstraction.Common;
using Abstractions.Abstraction.Database.Repository;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Abstractions.Abstraction.Database.DI
{
    public static class AbstractionDatabaseDI
    {
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services, string connectionString, string databaseName)
        {
            // MongoDB Client registration
            services.AddSingleton<IMongoClient>(sp => new MongoClient(connectionString));
            services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));
            
            // Repository registrations
            services.AddScoped(typeof(IMongoRepositoryBasic<>), typeof(MongoRepositoryBasic<>));
            services.AddScoped(typeof(IMongoRepositoryAdvanced<>), typeof(MongoRepositoryAdvanced<>));
            
            return services;
        }
    }
}