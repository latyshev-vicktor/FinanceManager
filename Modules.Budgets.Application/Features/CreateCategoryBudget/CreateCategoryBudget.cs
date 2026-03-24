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
using static SharedKernel.Constants;

namespace Modules.Budgets.Features.Features.CreateCategoryBudget
{
    public sealed class CreateCategoryBudget : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/category-budget", Handle)
                .RequiredPermissions(permissions: Permissions.CreateCategoryBudget)
                .WithTags("CategoryBudget");
                
        }

        private async Task<IResult> Handle(
            [FromBody] CreateCategoryBudgetRequest request,
            IMediator mediator,
            CancellationToken token)
        {
            var command = request.MapToCommand();
            var result = await mediator.Send(command, token);

            return result.Match(
                id => Results.Ok(id),
                error => error.ToProblem());
        }
    }

    public record CreateCategoryBudgetRequest(Guid BudgetPeriodId, Guid CategoryId, decimal PlannedAmount);
    public record CreateCategoryBudgetCommand(Guid BudgetPeriodId, Guid CategoryId, decimal PlannedAmount) : IRequest<ErrorOr<Guid>>;

    public sealed class CreateCategoryBudgetCommandHandler(BudgetDbContext dbContext, ILogger<CreateCategoryBudgetCommandHandler> logger) : IRequestHandler<CreateCategoryBudgetCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(CreateCategoryBudgetCommand request, CancellationToken cancellationToken)
        {
            var categoryBudgetSpec = 
                CategoryBudgetSpecification.ByBudgetPeriodId(request.BudgetPeriodId) 
                & CategoryBudgetSpecification.ByCategoryId(request.CategoryId);

            var existCategoryBudget = await dbContext
                .CategoryBudgets
                .AsNoTracking()
                .Where(categoryBudgetSpec)
                .AnyAsync(cancellationToken);

            if (existCategoryBudget)
            {
                var errorMessage = "Такая категории бюджетного периода уже есть";
                logger.LogError(errorMessage);
                return Error.Validation(code: "CategoryBudget.AlreadyExist", description: errorMessage);
            }

            var categorySpec = CategorySpecification.ById(request.CategoryId);
            var existCategory = await dbContext
                .Categories
                .AsNoTracking()
                .Where(categorySpec)
                .AnyAsync(cancellationToken);

            if(!existCategory)
            {
                var errorMessage = "Категории с Id {CategoryId} не найдено";
                logger.LogError(errorMessage, request.CategoryId);
                return Error.NotFound(code: "CategoryBudget.CategoryNotFound", description: "Не найдена категория с переданным Id");
            }

            var budgetPeriodSpec = BudgetPeriodSpecification.ById(request.BudgetPeriodId);
            var existBudgetPeriod = await dbContext
                .BudgetPeriods
                .AsNoTracking()
                .Where(budgetPeriodSpec)
                .AnyAsync(cancellationToken);

            if (!existBudgetPeriod)
            {
                var errorMessage = "Бюджетного периода с Id {BudgetPeriodId} не найдено";
                logger.LogError(errorMessage, request.BudgetPeriodId);
                return Error.NotFound(code: "CategoryBudget.BudgetPeriodNotFound", description: "Не найден бюджетный период с переданным Id");
            }

            var categoryBudgetResult = CategoryBudgetEntity.Create(request.BudgetPeriodId, request.CategoryId, request.PlannedAmount);
            if (categoryBudgetResult.IsError)
            {
                logger.LogError(categoryBudgetResult.FirstError.Description);
                return categoryBudgetResult.FirstError;
            }

            await dbContext.CategoryBudgets.AddAsync(categoryBudgetResult.Value, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return categoryBudgetResult.Value.Id;
        }
    }
}
