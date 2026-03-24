using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Modules.Budgets.Domain.Specifications;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Infrastructure.Authorize;
using System.Security.Claims;
using static SharedKernel.Constants;

namespace Modules.Budgets.Features.Features.GetExpensesByPeriod
{
    public sealed class GetExpensesByPeriod : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/expenses", Handle)
                .RequiredPermissions(permissions: Permissions.ReadExpense)
                .WithTags("Expenses");
        }

        private async Task<IResult> Handle(
            [FromQuery] int month,
            [FromQuery] int year,
            IMediator mediator,
            HttpContext context,
            CancellationToken token)
        {
            var userId = Guid.Parse(context.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value!);
            var query = new GetExpensesByPeriodQuery(userId, month, year);
            var result = await mediator.Send(query, token);

            return Results.Ok(result);
        }
    }

    /// <summary>
    /// Response
    /// </summary>
    public record ExpensesDto(Guid Id, string CategoryName, decimal Amount, string Description, DateOnly Date);

    /// <summary>
    /// Query
    /// </summary>
    public record GetExpensesByPeriodQuery(Guid UserId, int Month, int Year) : IRequest<List<ExpensesDto>>;

    /// <summary>
    /// QueryHandler
    /// </summary>
    /// <param name="dbContext"></param>
    public class GetExpensesByPeriodQueryHandler(BudgetDbContext dbContext) : IRequestHandler<GetExpensesByPeriodQuery, List<ExpensesDto>>
    {
        public async Task<List<ExpensesDto>> Handle(GetExpensesByPeriodQuery request, CancellationToken cancellationToken)
        {
            var budgetPeriodSpec = BudgetPeriodSpecification.ByUserId(request.UserId)
                & BudgetPeriodSpecification.ByMonth(request.Month)
                & BudgetPeriodSpecification.ByYear(request.Year);

            var budgetPeriodId = await dbContext
                .BudgetPeriods
                .Where(budgetPeriodSpec)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (budgetPeriodId == default)
            {
                return [];
            }

            var expensesSpec = ExpenseSpecification.ByBudgetPeriodId(budgetPeriodId);

            var expenses = await dbContext
                .Expenses
                .Where(expensesSpec)
                .Select(x => new ExpensesDto(
                    x.Id,
                    x.CategoryBudget!.Category!.Name.Value,
                    x.Amount.Value,
                    x.Description.Value,
                    x.Date))
                .ToListAsync(cancellationToken);

            return expenses;
        }
    }
}
