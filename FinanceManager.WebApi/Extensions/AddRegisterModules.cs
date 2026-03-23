using Modules.Budgets.Features;
using Modules.Budgets.Infrastructure;
using Modules.Identities.Features;
using Modules.Identities.Infrastructure;

namespace FinanceManager.WebApi.Extensions
{
    public static class AddRegisterModules
    {
        /// <summary>
        /// Регистрация зависимостей всех модулей
        /// </summary>
        /// <returns></returns>
        public static IServiceCollection AddModules(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddBudgetModule()
                .AddBudgetInfrastructure(configuration);

            services.AddIdentityModule()
                .AddIdentityInfrastructure(configuration);

            return services;
        }
    }
}
