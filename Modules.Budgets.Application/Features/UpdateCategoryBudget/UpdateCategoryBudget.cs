using Carter;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Modules.Budgets.Domain.Specifications;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Extensions;

namespace Modules.Budgets.Features.Features.UpdateCategoryBudget
{
    public sealed class UpdateCategoryBudget : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/category-budget", Handle);
        }

        private async Task<IResult> Handle(
            [FromBody]UpdateCategoryBudgetRequest request,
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

    /// <summary>
    /// Request
    /// </summary>
    public record UpdateCategoryBudgetRequest(Guid Id, decimal PlannedAmount);

    /// <summary>
    /// Command
    /// </summary>
    public record UpdateCategoryBudgetCommand(Guid Id, decimal PlannedAmount) : IRequest<ErrorOr<Guid>>;

    public class UpdateCategoryBudgetCommandHandler(BudgetDbContext dbContext) : IRequestHandler<UpdateCategoryBudgetCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(UpdateCategoryBudgetCommand request, CancellationToken cancellationToken)
        {
            var categoryBudget = await dbContext
                .CategoryBudgets
                .Where(CategoryBudgetSpecification.ById(request.Id))
                .FirstOrDefaultAsync(cancellationToken);

            if(categoryBudget == null)
            {
                return Error.NotFound(code: "UpdateCategoryBudget.NotFound", description: "Не найдена категория бюджетного периода по переданному идентификатору");
            }

            var updatePlannedAmountResult = categoryBudget.UpdatePlannedAmount(request.PlannedAmount);
            if (updatePlannedAmountResult.IsError)
            {
                return updatePlannedAmountResult.FirstError;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return categoryBudget.Id;
        }
    }
}
