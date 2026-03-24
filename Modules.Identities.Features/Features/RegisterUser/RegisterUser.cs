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
using Modules.Identities.Domain.Entities;
using Modules.Identities.Domain.Specifications;
using Modules.Identities.Infrastructure.Database;
using SharedKernel.Extensions;
using static SharedKernel.Constants;

namespace Modules.Identities.Features.Features.RegisterUser
{
    public sealed class RegisterUser : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/account", Handle)
                .AllowAnonymous()
                .WithTags("Accounts");
        }

        private async Task<IResult> Handle(
            [FromBody] RegisterUserRequest request,
            IMediator mediator,
            CancellationToken cancellationToken)
        {
            var command = request.MapToCommand();
            var result = await mediator.Send(command, cancellationToken);

            return result.Match(
                    success => Results.Ok(),
                    errors => errors.ToProblem());
        }
    }

    public record RegisterUserRequest(
        string UserName,
        string Email,
        string Password,
        string FirstName,
        string LastName,
        DateOnly BirthDay);

    public record RegisterUserCommand(
        string UserName,
        string Email,
        string Password,
        string FirstName,
        string LastName,
        DateOnly BirthDay) : IRequest<ErrorOr<Success>>;

    public sealed class RegisterUserCommandHandler(
        IdentityDbContext dbContext, 
        ILogger<RegisterUserCommandHandler> logger,
        IPasswordHasher passwordHasher) : IRequestHandler<RegisterUserCommand, ErrorOr<Success>>
    {
        public async Task<ErrorOr<Success>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Начало регистрации пользователя с Email {UserEmail}", request.Email);

            var existUserByEmail = await dbContext
                .Users
                .AsNoTracking()
                .Where(UserSpecification.ByEmail(request.Email))
                .AnyAsync(cancellationToken);

            if (existUserByEmail)
            {
                return Error.Validation(code: "User.Email", description: "Пользователь с таким email уже существует");
            }

            var simpleUserRole = await dbContext.Roles.Where(x => x.Name == Roles.SimpleUser).FirstOrDefaultAsync(cancellationToken);
            if(simpleUserRole is null)
            {
                logger.LogError("Роль {RoleName} не найдена в базе данных при регистрации пользователя с Email {UserEmail}", Roles.SimpleUser, request.Email);
                return Error.Validation(code: "User.Roles", description: "Не найдена роль пользователя для регистрации");
            }

            var passwordHash = passwordHasher.HashPassword(request.Password);

            var userResult = UserEntity.Create(
                request.BirthDay, 
                passwordHash, 
                request.UserName,
                request.Email, 
                request.FirstName, 
                request.LastName);

            if (userResult.IsError)
            {
                logger.LogError("Ошибка при создании пользователя с Email {UserEmail}: {@Errors}", request.Email, userResult.Errors);
                return userResult.FirstError;
            }

            userResult.Value.AddRole(simpleUserRole);

            await dbContext.Users.AddAsync(userResult.Value, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Успешное окончание регистрации пользователя с Email {UserEmail}", request.Email);
            return Result.Success;
        }
    }
}
