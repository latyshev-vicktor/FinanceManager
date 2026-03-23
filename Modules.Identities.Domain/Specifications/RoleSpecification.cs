using Modules.Identities.Domain.Entities;
using NSpecifications;

namespace Modules.Identities.Domain.Specifications
{
    public static class RoleSpecification
    {
        public static Spec<RoleEntity> ById(Guid id)
            => new(x => x.Id == id);
    }
}
