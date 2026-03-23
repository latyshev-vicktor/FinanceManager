using Microsoft.AspNetCore.Authorization;
using Modules.Identities.Infrastructure.Authentication.Requirement;

namespace SharedKernel.Infrastructure.Authorize.RequirementHandlers
{
    public class PermissionRequirementHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var user = context.User;
            if(user == null || user.Identity?.IsAuthenticated is false)
            {
                return Task.CompletedTask;
            }

            var permissions = user.Claims.Where(x => x.Type == "permission").Select(x => x.Value).ToList();

            if(permissions.Count == 0)
            {
                return Task.CompletedTask;
            }

            if (permissions.Intersect(requirement.Permissions).Any())
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
