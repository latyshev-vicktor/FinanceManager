using FluentValidation;
using Modules.Identities.Domain.ValueObjects;
using SharedKernel.Extensions;

namespace Modules.Identities.Features.Features.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email).MustBeValueObject(Email.Create);
            RuleFor(x => x.Password).NotEmpty().NotNull().WithMessage("Пароль не может быть пустым");
        }
    }
}
