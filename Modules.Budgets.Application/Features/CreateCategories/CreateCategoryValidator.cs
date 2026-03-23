using FluentValidation;
using Modules.Budgets.Domain.Entities;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Extensions;

namespace Modules.Budgets.Features.Features.CreateCategories
{
    public class CreateCategoryValidator : AbstractValidator<CrateCategoryCommand>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Идентификатор пользователя не может быть пустым");
            RuleFor(x => x.Name).MustBeValueObject(CategoryName.Create);
            RuleFor(x => x.Icon).MaximumLength(CategoryEntity.MAX_LENGTH_ICON).WithMessage($"Максимальная длина иконки - {CategoryEntity.MAX_LENGTH_ICON} символов");
            RuleFor(x => x.Color).MaximumLength(CategoryEntity.MAX_LENGTH_COLOR).WithMessage($"Максимальная длина цвета - {CategoryEntity.MAX_LENGTH_COLOR} символов");
        }
    }
}
