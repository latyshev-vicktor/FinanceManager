using ErrorOr;
using SharedKernel.Models;

namespace Modules.Identities.Domain.Entities
{
    public class RoleEntity(string name, string description, bool isDefault = false) : BaseEntity
    {
        public string Name { get; private set; } = name;
        public string Description { get; private set; } = description;

        private readonly List<UserEntity> _users = [];
        public IReadOnlyList<UserEntity> Users => _users;

        public bool IsDefault { get; } = isDefault;

        private readonly List<PermissionEntity> _permissions = [];
        public IReadOnlyList<PermissionEntity> Permissions => _permissions;

        #region DDD-методы
        public ErrorOr<Success> SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return Error.Validation(code: "Role.Name", description: "Название роли должно быть заполнено");
            }

            Name = name;

            return Result.Success;
        }

        public ErrorOr<Success> SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return Error.Validation(code: "Role.Description", description: "Описание роли должно быть заполнено");
            }

            Description = description;

            return Result.Success;
        }

        public void AddPermissions(PermissionEntity permission)
        {
            if (_permissions.Any(x => x.Id == permission.Id))
                return;

            _permissions.Add(permission);
        }

        #endregion
    }
}
