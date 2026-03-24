using CSharpFunctionalExtensions;
using ErrorOr;

namespace Modules.Budgets.Domain.ValueObjects
{
    public class ExpenseDescription : ValueObject
    {
        public const int MAX_LENGTH = 40;
        public string Value { get; }

        protected ExpenseDescription()
        {
            
        }

        protected ExpenseDescription(string description) 
        {
            Value = description;
        }

        public static ErrorOr<ExpenseDescription> Create(string description)
        {
            List<Error> errors = [];

            if (string.IsNullOrWhiteSpace(description))
            {
                errors.Add(Error.Validation(code: "Expense.Description", "Описание не может быть пустым"));
            }

            if (description.Length > MAX_LENGTH)
            {
                errors.Add(Error.Validation(code: "Expense.Description", $"Описание превышает лимит в {MAX_LENGTH} символов"));
            }

            if (errors.Count != 0)
            {
                return errors;
            }

            return new ExpenseDescription(description);
        }


        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
