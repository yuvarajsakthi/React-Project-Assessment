using ArtMart.Infrastructure.Data;
using ArtMart.Infrastructure.Repositories.Interfaces;
using ArtMart.Infrastructure.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArtMart.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ArtMartDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("ArtMartDbConnection"),
                    b => {
                        b.MigrationsAssembly("ArtMart.Infrastructure");
                        b.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                    }
                ));

            // Repositories
            services.AddScoped(typeof(IArtMartRepository<>), typeof(ArtMartRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IArtworkRepository, ArtworkRepository>();
            services.AddScoped<IBidRepository, BidRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            return services;
        }
    }
}