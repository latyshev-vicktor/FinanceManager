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

namespace Modules.Budgets.Features.Features.CreateBudgetPeriod
{
    public sealed class CreateBudgetPeriod : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/budget-periods", Handle)
                .RequiredPermissions(Permissions.CreateBudgetPeriod)
                .WithTags("BudgetPeriods");
        }

        private async Task<IResult> Handle(
            [FromBody] CreateBudgetPeriodRequest request,
            IMediator mediator,
            HttpContext context)
        {
            var userId = Guid.Parse(context.User?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value!);
            var command = new CreateBudgetPeriodCommand(userId, request.Month, request.Year);
            var result = await mediator.Send(command);

            return result.Match(
                budgetPeriodId => Results.Ok(budgetPeriodId),
                error => error.ToProblem());
        }
    }

    public record CreateBudgetPeriodRequest(int Month, int Year);
    public record CreateBudgetPeriodCommand(Guid UserId, int Month, int Year) : IRequest<ErrorOr<Guid>>;

    public class CreateBudgetPeriodCommandHandler(BudgetDbContext dbContext, ILogger<CreateBudgetPeriodCommandHandler> logger) : IRequestHandler<CreateBudgetPeriodCommand, ErrorOr<Guid>>
    {
        public async Task<ErrorOr<Guid>> Handle(CreateBudgetPeriodCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Начался процесс создания бюджетного периода для пользователя с Id {UserId}", request.UserId);

            var spec = BudgetPeriodSpecification.ByUserId(request.UserId) 
                & BudgetPeriodSpecification.ByMonth(request.Month) 
                & BudgetPeriodSpecification.ByYear(request.Year);


            var existBudgetPeriod = await dbContext
                .BudgetPeriods
                .AsNoTracking()
                .Where(spec)
                .AnyAsync(cancellationToken);

            if (existBudgetPeriod)
            {
                logger.LogError("Для пользователя с Id {UserId} период с заданными настройками уже существуе", request.UserId);
                return Error.Validation(code: "BudgetPeriod.AlreadyExist", description: "Период с заданными настройками уже существует");
            }

            var budgetPeriodResult = BudgetPeriodEntity.Create(request.UserId, request.Month, request.Year);
            if (budgetPeriodResult.IsError)
            {
                logger.LogError("Ошибка при создании бюдженого периода для пользователя с Id {UserId}: {Error}", request.UserId, budgetPeriodResult.FirstError.Description);
                return budgetPeriodResult.Errors;
            }

            await dbContext.BudgetPeriods.AddAsync(budgetPeriodResult.Value, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Закончился процесс создания бюджетного периода для пользователя с Id {UserId}", request.UserId);

            return budgetPeriodResult.Value.Id;
        }
    }
}
