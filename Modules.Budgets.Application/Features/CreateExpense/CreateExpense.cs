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

namespace Modules.Budgets.Features.Features.CreateExpense
{
    public sealed class CreateExpense : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/expenses", Handle)
                .RequiredPermissions(permissions: Permissions.CreateExpense)
                .WithTags("Expenses");
        }

        private async Task<IResult> Handle(
            [FromBody] CreateExpenseRequest request,
            IMediator mediator,
            HttpContext context,
            CancellationToken token)
        {
            var userId = Guid.Parse(context.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value!);
            var command = new CreateExpenseCommand(request.CategoryBudgetId, userId, request.Description, request.Amount);
            var result = await mediator.Send(command, token);


            return result.Match(
                id => Results.Ok(id),
                error => error.ToProblem());
        }
    }

    public record CreateExpenseRequest(Guid CategoryBudgetId, string Description, decimal Amount);
    public record CreateExpenseCommand(Guid CategoryBudgetId, Guid UserId, string Description, decimal Amount) : IRequest<ErrorOr<Guid>>;

    public sealed class CreateExpenseCommandHandler(BudgetDbContext dbContext, ILogger<CreateExpenseCommandHandler> logger) : IRequestHandler<CreateExpenseCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Начало процесса создания Расхода для пользователя с Id {UserId}", request.UserId);

            var existCategoryBudget = await dbContext
                .CategoryBudgets
                .AsNoTracking()
                .Where(CategoryBudgetSpecification.ById(request.CategoryBudgetId))
                .AnyAsync(cancellationToken);

            if (!existCategoryBudget)
            {
                var errorMessage = "Не найдена категория бюджета с Id {CategoryBudgetId}";
                logger.LogError(errorMessage, request.CategoryBudgetId);
                return Error.NotFound(code: "CreateExpense.CategoryBudgetNotFound", description: errorMessage);
            }

            var expenseResult = ExpenseEntity.Create(request.CategoryBudgetId, request.UserId, request.Description, request.Amount);
            if (expenseResult.IsError)
            {
                logger.LogError("Ошибка при создании расходов для пользователя с Id {UserId}: {ErrorExpense}", request.UserId, expenseResult.FirstError.Description);
                return expenseResult.FirstError;
            }

            await dbContext.Expenses.AddAsync(expenseResult.Value, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Окончание процесса создания Расхода с названием {ExpenseDescription} для пользователя с Id {UserId}", expenseResult.Value.Description.Value, request.UserId);

            return expenseResult.Value.Id;
        }
    }
}
