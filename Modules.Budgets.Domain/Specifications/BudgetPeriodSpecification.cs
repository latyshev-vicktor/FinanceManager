using Modules.Budgets.Domain.Entities;
using NSpecifications;

namespace Modules.Budgets.Domain.Specifications
{
    public static class BudgetPeriodSpecification
    {
        public static Spec<BudgetPeriodEntity> ById(Guid id)
            => new(x => x.Id == id);

        public static Spec<BudgetPeriodEntity> ByUserId(Guid userId)
            => new(x => x.OwnedUserId == userId);

        public static Spec<BudgetPeriodEntity> ByMonth(int month)
            => new(x => x.Month == month);

        public static Spec<BudgetPeriodEntity> ByYear(int year)
            => new(x => x.Year == year);
    }
}
