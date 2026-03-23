using CSharpFunctionalExtensions;
using ErrorOr;
using System.Text.RegularExpressions;

namespace Modules.Identities.Domain.ValueObjects
{
    public partial class Email : ValueObject
    {
        private const string PATTERN = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        public string Value { get; }
        protected Email()
        {
            
        }

        protected Email(string email)
        {
            Value = email;
        }

        public static ErrorOr<Email> Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Error.Validation(code: "Email", description: "Email не может быть пустым");
            }

            if (!Regex.IsMatch(email, PATTERN, RegexOptions.IgnoreCase))
            {
                return Error.Validation(code: "Email", description: "Некорректный формат email");
            }

            return new Email(email);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
