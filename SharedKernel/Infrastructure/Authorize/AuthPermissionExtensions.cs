using Microsoft.AspNetCore.Builder;
using Modules.Identities.Infrastructure.Authentication.Requirement;

namespace SharedKernel.Infrastructure.Authorize
{
    public static class AuthPermissionExtensions
    {
        public static IEndpointConventionBuilder RequiredPermissions<TBuilder>(this TBuilder builder, params string[] permissions)
            where TBuilder : IEndpointConventionBuilder
        {
            builder.RequireAuthorization(policy =>
            {
                policy.AddRequirements(new PermissionRequirement(permissions));
            });

            return builder;
        }
    }
}
