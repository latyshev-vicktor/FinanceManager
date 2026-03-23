using Modules.Identities.Infrastructure.Options;

namespace FinanceManager.WebApi.Extensions
{
    public static class ConfigureExtensions
    {
        public static IServiceCollection AddCustomConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Name));
            return services;
        }
    }
}
