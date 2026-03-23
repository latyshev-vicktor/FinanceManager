using CSharpFunctionalExtensions;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Budgets.Domain.ValueObjects
{
    public class ExpenseAmount : ValueObject
    {
        public decimal Value { get; }

        protected ExpenseAmount()
        {
            
        }
        protected ExpenseAmount(decimal amount)
        {
            Value = amount;
        }

        public static ErrorOr<ExpenseAmount> Create(decimal amount)
        {
            if(amount < 1)
            {
                return Error.Validation(code: "Expense.Amount", description: "Сумма не может быть меньше 1");
            }

            return new ExpenseAmount(amount);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
