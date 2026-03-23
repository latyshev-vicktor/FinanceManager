using ErrorOr;
using Modules.Identities.Domain.ValueObjects;
using SharedKernel.Models;

namespace Modules.Identities.Domain.Entities
{
    public class UserEntity : BaseEntity
    {
        public DateOnly Birthday { get; private set;  }
        public string PasswordHash { get; private set; }
        public string UserName { get; private set; }
        public Email Email { get; private set; }
        public FullName FullName {  get; private set; }

        private readonly List<RoleEntity> _roles = [];
        public IReadOnlyList<RoleEntity> Roles => _roles;
        public bool IsBlocked { get; private set;  }

        #region Конструкторы
        protected UserEntity()
        {
            
        }

        protected UserEntity(
            DateOnly birthday, 
            string passwordHash,
            string userName,
            Email email,
            FullName fullName)
        {
            Birthday = birthday;
            PasswordHash = passwordHash;
            UserName = userName;
            Email = email;
            FullName = fullName;
            IsBlocked = false;
        }
        #endregion

        #region DDD-методы
        public static ErrorOr<UserEntity> Create(
            DateOnly birthday,
            string passwordHash,
            string userName,
            string email,
            string firstName,
            string lastName)
        {
            if(birthday == default)
            {
                return Error.Validation(code: "User.Birthday", description: "Дата рождения должна быть заполнена");
            }

            if(string.IsNullOrWhiteSpace(passwordHash))
            {
                return Error.Validation(code: "User.PasswordHash", description: "Пароль должен быть заполнен");
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                return Error.Validation(code: "User.UserName", description: "Имя пользователя должно быть заполнено");
            }

            var emailResult = Email.Create(email);
            if (emailResult.IsError)
            {
                return emailResult.FirstError;
            }

            var fullNameResult = FullName.Create(firstName, lastName);
            if (fullNameResult.IsError)
            {
                return fullNameResult.FirstError;
            }

            return new UserEntity(
                birthday,
                passwordHash,
                userName,
                emailResult.Value,
                fullNameResult.Value);
        }

        public ErrorOr<Success> SetBirthday(DateOnly birthday)
        {
            if(birthday == default)
            {
                return Error.Validation(code: "User.Birthday", description: "Дата рождения должна быть заполнена");
            }

            Birthday = birthday;
            return Result.Success;
        }

        public void BlockedUser()
        {
            IsBlocked = true;
        }

        public void UnBlockedUser() 
        { 
            IsBlocked = false; 
        }

        public void AddRole(RoleEntity role)
        {
            if(_roles.Any(x => x.Id == role.Id))
            {
                return;
            }
            _roles.Add(role);
        }

        #endregion
    }
}
