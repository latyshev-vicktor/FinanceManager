using Carter;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Modules.Identities.Application.Services;
using Modules.Identities.Domain.Specifications;
using Modules.Identities.Infrastructure.Database;
using SharedKernel.Extensions;

namespace Modules.Identities.Features.Features.Login
{
    public sealed class Login : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/account/login", Handle)
                .AllowAnonymous()
                .WithTags("Accounts");
        }

        private async Task<IResult> Handle(
            [FromBody] LoginRequest request,
            HttpContext httpContext,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            var command = request.MapToCommand();
            var result = await mediator.Send(command, cancellationToken);

            return result.Match(
                success =>
                {
                    return Results.Ok(success);
                },
                error => error.ToProblem());
        }
    }

    public record LoginRequest(string Email, string Password);

    public record LoginCommand(string Email, string Password) : IRequest<ErrorOr<LoginResponse>>;

    public record LoginResponse(string AccessToken);

    public sealed class LoginCommandHandler(
        IdentityDbContext dbContext,
        ILogger<LoginCommandHandler> logger,
        IPasswordHasher passwordHasher,
        ITokenService tokenService) : IRequestHandler<LoginCommand, ErrorOr<LoginResponse>>
    {
        public async Task<ErrorOr<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Попытка входа в систему для пользователя по Email {UserEmail}", request.Email);

            var spec = UserSpecification.ByEmail(request.Email);

            var user = await dbContext
                .Users
                .AsNoTracking()
                .Where(spec)
                .Include(x => x.Roles)
                    .ThenInclude(x => x.Permissions)
                .FirstOrDefaultAsync(cancellationToken);

            if(user == null)
            {
                logger.LogInformation("Ошибка при входк в систему: не найден пользователь по Email {UserEmail}", request.Email);
                return Error.Validation(code: "User", "Неправильные логин или пароль");
            }

            var correctPassword = passwordHasher.VerifyHashedPassword(request.Password, user.PasswordHash);
            if(!correctPassword)
            {
                logger.LogInformation("Ошибка при входк в систему: не найден пользователь по Email {UserEmail}", request.Email);
                return Error.Validation(code: "User", "Неправильные логин или пароль");
            }

            var token = await tokenService.GenerateAccessToken(user);

            return new LoginResponse(token);
        }
    }
}
