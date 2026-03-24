using Modules.Budgets.Domain.Entities;

namespace Modules.Budgets.Features.Features.GetBudgetPeriods
{
    public static class GetBudgetPeriodsMapping
    {
        public static BudgetPeriodsReponse MapToResponse(this BudgetPeriodEntity entity)
            => new(entity.Id, entity.OwnedUserId, entity.Month, entity.Year);
    }
}
