using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace SharedKernel.MediatorPipeline
{
    public sealed class ValidationBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;   
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TRequest>(request);

            var validationFailures = await Task.WhenAll(
                _validators.Select(validator => validator.ValidateAsync(context)));

            var errors = validationFailures
                .Where(x => !x.IsValid)
                .SelectMany(x => x.Errors)
                .Select(failure => new ValidationFailure(failure.PropertyName, failure.ErrorMessage))
                .ToList();

            if(errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            var response = await next(cancellationToken);

            return response;
        }
    }
}
