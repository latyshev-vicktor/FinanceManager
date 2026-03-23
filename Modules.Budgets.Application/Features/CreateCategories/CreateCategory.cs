using Carter;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Modules.Budgets.Domain.Entities;
using Modules.Budgets.Domain.Specifications;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Extensions;
using SharedKernel.Infrastructure.Authorize;
using System.Security.Claims;
using static SharedKernel.Constants;

namespace Modules.Budgets.Features.Features.CreateCategories
{

    public sealed class CreateCategory : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/categories", Handle)
                .RequiredPermissions(permissions: Permissions.CreateCategory);
        }

        private async Task<IResult> Handle(
             [FromBody] CreateCategoryRequest request,
             HttpContext httpContext,
             IMediator mediator,
             CancellationToken cancellationToken)
        {
            if (Guid.TryParse(httpContext.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value, out var userId))
            {
                var result = await mediator.Send(new CrateCategoryCommand(userId, request.Name, request.Icon, request.Color), cancellationToken);
                if (result.IsError)
                {
                    return result.Errors.ToProblem();
                }

                return Results.Ok(result.Value);
            }

            return Results.Unauthorized();
        }
    }

    public record CreateCategoryRequest(string Name, string? Icon, string? Color);

    public record CrateCategoryCommand(Guid UserId, string Name, string? Icon, string? Color) : IRequest<ErrorOr<Guid>>;

    public sealed class CrateCategoryCommandHandler(
        ILogger<CrateCategoryCommandHandler> logger,
        BudgetDbContext dbContext) : IRequestHandler<CrateCategoryCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(CrateCategoryCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Начало процесса создания категории с названием {CategoryName} для пользователя с UserId {UserId}", request.Name, request.UserId);

            var spec = CategorySpecification.ByUserId(request.UserId)
                        & CategorySpecification.ByName(request.Name);

            var existCategoryByName = await dbContext
                .Categories
                .AsNoTracking()
                .AnyAsync(spec, cancellationToken);

            if(existCategoryByName)
            {
                logger.LogError("Категория с таким именем {CategoryName} для пользователя с UserId {UserId} уже существует", request.Name, request.UserId);
                return Error.Validation(code: $"{nameof(CrateCategoryCommandHandler)}", description: "Категория с таким именем уже существует");
            }

            var categoryResult = CategoryEntity.Create(request.UserId, request.Name, request.Icon, request.Color);

            if(categoryResult.IsError)
            {
                logger.LogError("Ошибка при создании категориии с наименованием {CategoryName} {@CreateCategoryError}", request.Name, categoryResult.FirstError);
                return categoryResult.FirstError;
            }

            await dbContext.Categories.AddAsync(categoryResult.Value, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Окончание процесса создания категории с названием {CategoryName} для пользователя с UserId {UserId}", request.Name, request.UserId);

            return categoryResult.Value.Id;
        }
    }
}
