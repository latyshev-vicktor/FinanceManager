using FluentValidation;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Budgets.Features.Features.CreateExpense
{
    public class CreateExpenseValidator : AbstractValidator<CreateExpenseCommand>
    {
        public CreateExpenseValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Не найден Id пользователя");
            RuleFor(x => x.CategoryBudgetId).NotEmpty().WithMessage("Не найдена категория внутри бюджета");
            RuleFor(x => x.Amount).MustBeValueObject(ExpenseAmount.Create);
            RuleFor(x => x.Description).MustBeValueObject(ExpenseDescription.Create);
        }
    }
}
