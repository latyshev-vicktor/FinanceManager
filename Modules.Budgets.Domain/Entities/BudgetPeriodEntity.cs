using ErrorOr;
using SharedKernel.Models;

namespace Modules.Budgets.Domain.Entities
{
    /// <summary>
    /// Бюджетный период
    /// </summary>
    public class BudgetPeriodEntity : BaseEntity
    {
        /// <summary>
        /// Id пользователя
        /// </summary>
        public Guid OwnedUserId { get; private set; }
        /// <summary>
        /// Месяц
        /// </summary>
        public int Month { get; private set; }
        /// <summary>
        /// Год
        /// </summary>
        public int Year { get; private set; }

        protected BudgetPeriodEntity() { }

        protected BudgetPeriodEntity(
            Guid ownedUserId,
            int month,
            int year)
        {
            OwnedUserId = ownedUserId;
            Month = month;
            Year = year;
        }

        public static ErrorOr<BudgetPeriodEntity> Create(
            Guid ownedUserId,
            int month,
            int year)
        {
            if(ownedUserId == default)
            {
                return Error.Validation(code: "BudgetPeriod.OwnedUserId", description: "Пользователь не найден");
            }

            if(month < 1 || month > 12)
            {
                return Error.Validation(code: "BudgetPeriod.Month", description: "Не корректное значение месяца");
            }

            if(year == 0)
            {
                return Error.Validation(code: "BudgetPeriod.Year", description: "Не корректное значение года");
            }

            return new BudgetPeriodEntity(
                ownedUserId: ownedUserId,
                month: month,
                year: year);
        }
    }
}
