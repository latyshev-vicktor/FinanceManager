using Modules.Budgets.Domain.Entities;
using NSpecifications;

namespace Modules.Budgets.Domain.Specifications
{
    public static class CategoryBudgetSpecification
    {
        public static Spec<CategoryBudgetEntity> ById(Guid id)
            => new(x => x.Id == id);

        public static Spec<CategoryBudgetEntity> ByCategoryId(Guid categoryId)
            => new(x => x.CategoryId == categoryId);

        public static Spec<CategoryBudgetEntity> ByBudgetPeriodId(Guid budgetPeriodId)
            => new(x => x.BudgetPeriodId == budgetPeriodId);
    }
}
