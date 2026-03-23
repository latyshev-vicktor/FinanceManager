using Carter;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Modules.Budgets.Domain.Specifications;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Extensions;
using SharedKernel.Infrastructure.Authorize;
using System.Security.Claims;
using static SharedKernel.Constants;

namespace Modules.Budgets.Features.Features.UpdateCategories
{
    public sealed class UpdateCategory : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/categories/{id}", Handle)
                .RequiredPermissions(permissions: Permissions.CreateCategory); ;
        }

        private async Task<IResult> Handle(
            [FromRoute]Guid id,
            [FromBody] UpdateCategoryRequest request,
            IMediator mediator,
            HttpContext httpContext,
            CancellationToken token)
        {
            if (Guid.TryParse(httpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value, out var userId))
            {
                var command = new UpdateCategoryCommand(userId, request.Name, request.Id, request.Icon, request.Color);
                var result = await mediator.Send(command, token);

                return result.Match(
                    categoryId => Results.Ok(categoryId),
                    error => error.ToProblem());
            }

            return Results.Unauthorized();
        }
    }

    public record UpdateCategoryRequest(string Name, Guid Id, string Icon, string Color);

    public record UpdateCategoryCommand(Guid UserId, string Name, Guid Id, string Icon, string Color) : IRequest<ErrorOr<Guid>>;

    public class UpdateCategoryCommandHandler(
        ILogger<UpdateCategoryCommandHandler> logger,
        BudgetDbContext dbContext) : IRequestHandler<UpdateCategoryCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Начало процесса обновления данных по Категории с {CategoryId}", request.Id);

            var category = await dbContext.Categories.FirstOrDefaultAsync(CategorySpecification.ById(request.Id), cancellationToken);
            if (category == null)
            {
                logger.LogError("Не найдена категория по Id {CategoryId}", request.Id);
                return Error.NotFound(code: "Category.NotFound", "Не найдена категория по переданному идентификатору");
            }

            if(category.OwnerUserId != request.UserId)
            {
                logger.LogError("Категория по Id {CategoryId} не принадлежит пользователю с Id {UserId}", request.Id, request.UserId);
                return Error.Forbidden(code: "Category.UserNotAvaliable", "Категория не принадлежит текущему пользователюs");
            }

            var nameResult = category.SetName(request.Name);
            if (nameResult.IsError)
            {
                return nameResult.FirstError;
            }

            category.SetColor(request.Color);
            category.SetIcon(request.Icon);

            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Конец процесса обновления данных по Категории с {CategoryId}", request.Id);

            return category.Id;
        }
    }
}
