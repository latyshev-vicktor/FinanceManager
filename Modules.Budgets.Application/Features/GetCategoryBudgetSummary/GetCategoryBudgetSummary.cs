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

namespace Modules.Budgets.Features.Features.GetCategoryBudgetSummary
{
    public sealed class GetCategoryBudgetSummary : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/category-budget/summary", Handle)
                .RequiredPermissions(permissions: Permissions.ReadCategoryBudget)
                .WithTags("CategoryBudget");
        }

        private async Task<IResult> Handle(
            [FromQuery]int month,
            [FromQuery]int year,
            HttpContext context,
            IMediator mediator,
            CancellationToken token)
        {
            var userId = Guid.Parse(context.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value!);
            var query = new GetCategoryBudgetSummaryQuery(userId, month, year);
            var result = await mediator.Send(query, token);
            return Results.Ok(result);
        }
    }

    public record GetCategoryBudgetSummaryQuery(Guid UserId, int Month, int Year) : IRequest<List<CategorySummaryDto>>;

    public class CategorySummaryDto
    {
        public string CategoryName { get; set; }
        public decimal Planned { get; set;  }
        public decimal Actual { get; set;  }
        public decimal Difference => Planned - Actual;
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class GetCategoryBudgetSummaryQueryHandler(BudgetDbContext dbContext) : IRequestHandler<GetCategoryBudgetSummaryQuery, List<CategorySummaryDto>>
    {
        public async Task<List<CategorySummaryDto>> Handle(GetCategoryBudgetSummaryQuery request, CancellationToken cancellationToken)
        {
            var budgetPeriodSpec = BudgetPeriodSpecification.ByUserId(request.UserId)
                & BudgetPeriodSpecification.ByMonth(request.Month)
                & BudgetPeriodSpecification.ByYear(request.Year);

            var budgetPeriodId = await dbContext
                .BudgetPeriods
                .AsNoTracking()
                .Where(budgetPeriodSpec)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if(budgetPeriodId == default)
            {
                return [];
            }


            var spec = CategoryBudgetSpecification.ByBudgetPeriodId(budgetPeriodId);

            return await dbContext
                .CategoryBudgets
                .AsNoTracking()
                .Where(spec)
                .Select(x => new CategorySummaryDto
                {
                    CategoryName = x.Category!.Name.Value,
                    Planned = x.PlannedAmount,
                    CreatedAt = x.CreatedAt,
                    Actual = dbContext.Expenses.AsNoTracking().Where(e => e.CategoryBudgetId == x.Id).Sum(x => (decimal?)x.Amount.Value) ?? 0
                })
                .ToListAsync(cancellationToken);
        }
    }
}
