using FluentValidation;

namespace Modules.Budgets.Features.Features.CreateCategoryBudget
{
    public class CreateCategoryBudgetValidator : AbstractValidator<CreateCategoryBudgetCommand>
    {
        public CreateCategoryBudgetValidator()
        {
            RuleFor(x => x.PlannedAmount).GreaterThanOrEqualTo(0).WithMessage("Плановая сумма не может быть отрицательной");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Не указана категория");
            RuleFor(x => x.BudgetPeriodId).NotEmpty().WithMessage("Не указан бюджетный период");
        }
    }
}
