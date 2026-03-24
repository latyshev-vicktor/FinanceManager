using ErrorOr;
using SharedKernel.Models;

namespace Modules.Budgets.Domain.Entities
{
    public class CategoryBudgetEntity : BaseEntity
    {
        /// <summary>
        /// Категория
        /// </summary>
        public Guid CategoryId { get; private set; }

        public CategoryEntity? Category { get; private set; }

        /// <summary>
        /// Период бюджетный
        /// </summary>
        public Guid BudgetPeriodId { get; private set; }
        public BudgetPeriodEntity? BudgetPeriod { get; private set; }

        public decimal PlannedAmount { get; private set; }

        #region Конструкторы
        protected CategoryBudgetEntity() { }

        protected CategoryBudgetEntity(Guid budgetPeriodId, Guid categoryId, decimal plannedAmount)
        {
            BudgetPeriodId = budgetPeriodId;
            CategoryId = categoryId;
            PlannedAmount = plannedAmount;
        }

        #endregion

        #region DDD-методы
        public static ErrorOr<CategoryBudgetEntity> Create(Guid budgetPeriodId, Guid categoryId, decimal plannedAmount)
        {
            if (budgetPeriodId == Guid.Empty)
            {
                return Error.Validation(code: "CategoryBudget.BudgetPeriodId", "Не указан бюджетный период");
            }
            if (categoryId == Guid.Empty)
            {
                return Error.Validation(code: "CategoryBudget.CategoryId", "Не указана категория");
            }
            if (plannedAmount < 0)
            {
                return Error.Validation(code: "CategoryBudget.PlannedAmount", "Плановая сумма не может быть отрицательной");
            }
            return new CategoryBudgetEntity(budgetPeriodId, categoryId, plannedAmount);
        }

        public ErrorOr<Success> UpdatePlannedAmount(decimal plannedAmount)
        {
            if (plannedAmount < 0)
            {
                return Error.Validation(code: "CategoryBudget.PlannedAmount", "Плановая сумма не может быть отрицательной");
            }

            PlannedAmount = plannedAmount;

            return Result.Success;
        }

        #endregion
    }
}
