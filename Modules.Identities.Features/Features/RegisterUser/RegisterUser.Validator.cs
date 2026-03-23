using FluentValidation;
using FluentValidation.Results;
using Modules.Identities.Domain.ValueObjects;
using SharedKernel.Extensions;

namespace Modules.Identities.Features.Features.RegisterUser
{
    public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().NotNull().WithMessage("Имя пользователя должно быть заполнено");
            RuleFor(x => x.BirthDay).NotEmpty().NotNull().WithMessage("Дата рождения должна быть заполнена");
            RuleFor(x => x.Email).MustBeValueObject(Email.Create);
            RuleFor(x => x.Password).NotEmpty().NotNull().WithMessage("Пароль должен быть заполнен");
            RuleFor(x => x).Custom((field, context) =>
            {
                var fullNameResult = FullName.Create(field.FirstName, field.LastName);
                if (fullNameResult.IsError)
                {
                    var firstError = fullNameResult.FirstError;
                    context.AddFailure(new ValidationFailure(firstError.Code, firstError.Description));
                }
            });
        }
    }
}
