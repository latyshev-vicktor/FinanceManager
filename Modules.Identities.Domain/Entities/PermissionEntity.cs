using SharedKernel.Models;

namespace Modules.Identities.Domain.Entities
{
    public class PermissionEntity(string name, string description) : BaseEntity
    {
        public string Name { get; private set; } = name;
        public string Description { get; private set; } = description;
        public List<RoleEntity> Roles { get; private set; } = [];
    }
}
