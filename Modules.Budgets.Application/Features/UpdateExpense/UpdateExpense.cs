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

namespace Modules.Budgets.Features.Features.UpdateExpense
{
    public sealed class UpdateExpense : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/expenses", Handle)
                .RequiredPermissions(permissions: Permissions.UpdateExpense)
                .WithTags("Expenses");
        }

        private async Task<IResult> Handle(
            [FromBody] UpdateExpenseRequest request,
            IMediator mediator,
            HttpContext context,
            CancellationToken token)
        {
            var userId = Guid.Parse(context.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value!);
            var command = new UpdateExpenseCommand(request.Id, userId, request.Amount, request.Description);
            var result = await mediator.Send(command, token);

            return result.Match(
                id => Results.Ok(id),
                error => error.ToProblem());
        }
    }

    /// <summary>
    /// Request
    /// </summary>
    public record UpdateExpenseRequest(Guid Id, decimal Amount, string Description);

    /// <summary>
    /// Command
    /// </summary>
    public record UpdateExpenseCommand(Guid Id, Guid UserId, decimal Amount, string Description) : IRequest<ErrorOr<Guid>>;

    /// <summary>
    /// Handler
    /// </summary>
    /// <param name=""></param>
    public class UpdateExpenseCommandHandler(BudgetDbContext dbContext, ILogger<UpdateExpenseCommandHandler> logger) : IRequestHandler<UpdateExpenseCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Начался процесс обновления Расходов по Id {ExpenseId}", request.Id);

            var expense = await dbContext
                .Expenses
                .Where(ExpenseSpecification.ById(request.Id))
                .FirstOrDefaultAsync(cancellationToken);

            if(expense == null)
            {
                logger.LogError("Не найден расход по переданному Id {ExpenseId}", request.Id);
                return Error.NotFound(code: "UpdateExpense.NotFound", description: "Не найден Расход по переданному идентификатору");
            }

            if(expense.OwnerUserId != request.UserId)
            {
                logger.LogError("Расход по переданному Id {ExpenseId} не принадлежит текущему пользователю {UserId}", request.Id, request.UserId);
                return Error.Forbidden(code: "UpdateExpense.Forbidden", description: "Расход не принадлежит текущему пользователю");
            }

            expense.SetAmount(request.Amount);
            expense.SetDescription(request.Description);

            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Окончание процесса обновления Расходов по Id {ExpenseId}", request.Id);

            return expense.Id;
        }
    }
}
