using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Identities.Infrastructure.Authentication.Requirement
{
    public class PermissionRequirement(string[] permissions) : IAuthorizationRequirement
    {
        public string[] Permissions { get; set; } = permissions;
    }
}
