using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBudgetInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionStr = configuration.GetConnectionString("DbConnection")
                ?? throw new ArgumentNullException("Не указана строка подключения к БД");

            services.AddDbContext<BudgetDbContext>(options =>
            {
                options.UseNpgsql(connectionStr, 
                    npgOptions => npgOptions.MigrationsHistoryTable(SchemaConstant.MigrationHistoryTableName, SchemaConstant.BudgetSchema));
            });

            return services;
        }
    }
}
