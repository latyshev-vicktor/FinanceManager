using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Modules.Budgets.Domain.Specifications;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Infrastructure.Authorize;
using System.Security.Claims;
using static SharedKernel.Constants;

namespace Modules.Budgets.Features.Features.GetBudgetPeriods
{
    public sealed class GetBudgetPeriods : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/budget-periods", Handle)
                .RequiredPermissions(permissions: Permissions.ReadBudgetPeriod)
                .WithTags("BudgetPeriods");
        }

        private async Task<IResult> Handle(
            IMediator mediator,
            HttpContext context,
            CancellationToken token)
        {
            var userId = Guid.Parse(context.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value!);

            var query = new GetBudgetPeriodsQuery(userId);
            var result = await mediator.Send(query, token);

            return Results.Ok(result);
        }
    }

    public record BudgetPeriodsReponse(Guid Id, Guid UserId, int Month, int Year);
    public record GetBudgetPeriodsQuery(Guid UserId) : IRequest<List<BudgetPeriodsReponse>>;

    public sealed class GetBudgetPeriodsQueryHandler(
        BudgetDbContext dbContext) : IRequestHandler<GetBudgetPeriodsQuery, List<BudgetPeriodsReponse>>
    {
        public async Task<List<BudgetPeriodsReponse>> Handle(GetBudgetPeriodsQuery request, CancellationToken cancellationToken)
        {
            var spec = BudgetPeriodSpecification.ByUserId(request.UserId);

            return await dbContext.BudgetPeriods
                .AsNoTracking()
                .Where(spec)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .Select(x => x.MapToResponse())
                .ToListAsync(cancellationToken);
        }
    }
}
