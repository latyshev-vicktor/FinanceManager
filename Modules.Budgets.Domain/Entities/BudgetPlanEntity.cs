using SharedKernel.Models;

namespace Modules.Budgets.Domain.Entities
{
    /// <summary>
    /// Бюджетный план
    /// </summary>
    public class BudgetPlanEntity : BaseEntity
    {
        /// <summary>
        /// Id категории
        /// </summary>
        public Guid CategoryId { get; private set; }
        public CategoryEntity? Category { get; private set; }
        /// <summary>
        /// Месяц
        /// </summary>
        public int Month { get; private set; }
        /// <summary>
        /// Год
        /// </summary>
        public int Year { get; private set; }
        /// <summary>
        /// Плановые затраты
        /// </summary>
        public decimal PlannedAmount { get; private set; }
    }
}
