using Microsoft.AspNetCore.Http;
using ErrorOr;

namespace SharedKernel.Extensions
{
    public static class EndpointApiExtensions
    {
        public static IResult ToProblem(this List<Error> errors)
        {
            if(errors.Count == 0)
            {
                return Results.Problem();
            }

            return CreateProblem(errors);
        }

        private static IResult CreateProblem(List<Error> errors)
        {
            var statusCode = errors.First().Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            return Results.ValidationProblem(errors.ToDictionary(x => x.Code, y => new[] { y.Description }),
                statusCode: statusCode);
        }
    }
}
