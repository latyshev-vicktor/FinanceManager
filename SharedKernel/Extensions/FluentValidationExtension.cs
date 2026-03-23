using ErrorOr;
using FluentValidation;
using FluentValidation.Results;

namespace SharedKernel.Extensions
{
    public static class FluentValidationExtension
    {
        public static IRuleBuilderOptionsConditions<T, TElement> MustBeValueObject<T, TElement, TValueObject>(
            this IRuleBuilder<T, TElement> ruleBuilder,
            Func<TElement, ErrorOr<TValueObject>> factoryMethod)
        {
            return ruleBuilder.Custom((value, context) =>
            {
                var result = factoryMethod(value);
                if (!result.IsError)
                    return;

                context.AddFailure(new ValidationFailure(result.FirstError.Code ?? string.Empty, result.FirstError.Description));
            });
        }
    }
}
