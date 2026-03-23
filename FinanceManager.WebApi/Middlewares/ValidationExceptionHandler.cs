using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.WebApi.Middlewares
{
    internal sealed class ValidationExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<ValidationExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is not ValidationException validationException)
            {
                return false;
            }

            logger.LogError(validationException, "Ошибка валидации запроса с путем {Path}", httpContext.Request.Path);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            var problemDetailsContext = new ProblemDetailsContext 
            {
                HttpContext = httpContext ,
                Exception = validationException,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Ошибка валидации запроса",
                    Detail = "Проверьте правильность данных в запросе и повторите попытку"
                }
            };

            var errors = validationException.Errors.GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key.ToLowerInvariant(), y => y.Select(x => x.ErrorMessage).ToArray());

            problemDetailsContext.ProblemDetails.Extensions.Add("errors", errors);

            return await problemDetailsService.TryWriteAsync(problemDetailsContext);
        }
    }
}
