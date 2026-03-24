using FluentValidation;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Extensions;

namespace Modules.Budgets.Features.Features.UpdateExpense
{
    public class UpdateExpenseValidator : AbstractValidator<UpdateExpenseCommand>
    {
        public UpdateExpenseValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Пользователь не может быть пустым");
            RuleFor(x => x.Amount).MustBeValueObject(ExpenseAmount.Create);
            RuleFor(x => x.Description).MustBeValueObject(ExpenseDescription.Create);
        }
    }
}
