namespace Modules.Budgets.Features.Features.UpdateCategoryBudget
{
    public static class UpdateCategoryBudgetMapping
    {
        public static UpdateCategoryBudgetCommand MapToCommand(this UpdateCategoryBudgetRequest request)
            => new(request.Id, request.PlannedAmount);
    }
}
