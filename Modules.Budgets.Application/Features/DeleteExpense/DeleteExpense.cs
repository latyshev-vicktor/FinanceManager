using Carter;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Modules.Budgets.Domain.Specifications;
using Modules.Budgets.Infrastructure.Database;
using SharedKernel.Extensions;
using SharedKernel.Infrastructure.Authorize;
using static SharedKernel.Constants;

namespace Modules.Budgets.Features.Features.DeleteExpense
{
    public sealed class DeleteExpense : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/expenses/{id}", Handle)
                .RequiredPermissions(permissions: Permissions.DeleteExpense)
                .WithTags("Expenses");
        }

        private async Task<IResult> Handle(
            Guid id,
            IMediator mediator,
            CancellationToken token)
        {
            var command = new DeleteExpenseCommand(id);
            var result = await mediator.Send(command, token);
            return result.Match(
                success => Results.Ok(),
                error => error.ToProblem());
        }
    }

    public record DeleteExpenseCommand(Guid Id) : IRequest<ErrorOr<Success>>;

    public class DeleteExpenseCommandHandler(BudgetDbContext dbContext) : IRequestHandler<DeleteExpenseCommand, ErrorOr<Success>>
    {
        public async Task<ErrorOr<Success>> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await dbContext.Expenses.Where(ExpenseSpecification.ById(request.Id)).FirstOrDefaultAsync(cancellationToken);
            if(expense == null)
            {
                return Error.Validation("DeleteExpense.NotFound", "Не найден расход по переданному Id");
            }
            
            expense.Delete();

            await dbContext.SaveChangesAsync(cancellationToken);

            return Result.Success;
        }
    }
}
