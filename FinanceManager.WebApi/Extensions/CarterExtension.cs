using Carter;
using Modules.Budgets.Features.Features;
using Modules.Identities.Features.Features;

namespace FinanceManager.WebApi.Extensions
{
    public static class CarterExtension
    {
        public static IServiceCollection AddCustomCarter(this IServiceCollection services)
        {
            _ = typeof(IdentityModuleMarker);
            _ = typeof(BudgetModuleMarker);

            services.AddCarter();
            return services;
        }
    }
}
