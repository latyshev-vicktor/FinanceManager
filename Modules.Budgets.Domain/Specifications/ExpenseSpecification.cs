using Modules.Budgets.Domain.Entities;
using NSpecifications;

namespace Modules.Budgets.Domain.Specifications
{
    public static class ExpenseSpecification
    {
        public static Spec<ExpenseEntity> ById(Guid id)
            => new(x => x.Id == id);
        public static Spec<ExpenseEntity> ByBudgetPeriodId(Guid budgetPeriodId)
            => new(x => x.CategoryBudget!.BudgetPeriodId == budgetPeriodId);

    }
}
