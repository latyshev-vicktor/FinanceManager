namespace Modules.Budgets.Features.Features.CreateCategoryBudget
{
    public static class CreateCategoryBudgetMapping
    {
        public static CreateCategoryBudgetCommand MapToCommand(this CreateCategoryBudgetRequest request)
            => new(request.BudgetPeriodId, request.CategoryId, request.PlannedAmount);
    }
}
