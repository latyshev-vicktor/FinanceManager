using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Identities.Application.Services;
using Modules.Identities.Infrastructure.Database;
using Modules.Identities.Infrastructure.Implementation.Services;
using SharedKernel.Infrastructure.Database;

namespace Modules.Identities.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<SeedService>();

            var connectionStr = configuration.GetConnectionString("DbConnection")
                ?? throw new ArgumentNullException("Не указана строка подключения к БД");

            services.AddDbContext<IdentityDbContext>(options =>
            {
                options.UseNpgsql(connectionStr,
                    npgOptions => npgOptions.MigrationsHistoryTable(SchemaConstant.MigrationHistoryTableName, SchemaConstant.IdentitySchema));
            });

            return services;
        }
    }
}
