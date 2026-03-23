using Modules.Identities.Domain.Entities;
using NSpecifications;

namespace Modules.Identities.Domain.Specifications
{
    public static class UserSpecification
    {
        public static Spec<UserEntity> ById(Guid id)
            => new(x => x.Id == id);

        public static Spec<UserEntity> ByEmail(string email)
            => new(x => x.Email.Value == email);

        public static Spec<UserEntity> ByPassword(string passwordHash)
            => new(x => x.PasswordHash == passwordHash);
    }
}
