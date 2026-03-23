using CSharpFunctionalExtensions;
using ErrorOr;

namespace Modules.Identities.Domain.ValueObjects
{
    public class FullName : ValueObject
    {
        public string FirstName { get; }
        public string LastName { get; }

        protected FullName()
        {
            
        }

        protected FullName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static ErrorOr<FullName> Create(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                return Error.Validation(code: "FullName.FirstName", description: "Имя не может быть пустым");
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                return Error.Validation(code: "FullName.LastName", description: "Фамилия не может быть пустой");
            }

            return new FullName(firstName, lastName);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }
    }
}
