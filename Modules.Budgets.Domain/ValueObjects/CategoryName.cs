using CSharpFunctionalExtensions;
using ErrorOr;

namespace Modules.Budgets.Domain.ValueObjects
{
    public class CategoryName : ValueObject
    {
        public const int MAX_LENGTH = 30;

        public string Value { get;  }

        protected CategoryName()
        {
            
        }

        protected CategoryName(string name)
        {
            Value  = name;
        }

        public static ErrorOr<CategoryName> Create(string name)
        {
            List<Error> errors = [];

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add(Error.Validation(code: "Category.Name", "Название категории не может быть пустым"));
            }

            if(name.Length > MAX_LENGTH)
            {
                errors.Add(Error.Validation(code: "Category.Name", $"Название категории превышает лимит в {MAX_LENGTH} символов"));
            }

            if (errors.Count != 0)
            {
                return errors;
            }

            return new CategoryName(name);
        }


        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
