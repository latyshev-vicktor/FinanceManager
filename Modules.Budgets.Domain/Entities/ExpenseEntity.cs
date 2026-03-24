using ErrorOr;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Models;

namespace Modules.Budgets.Domain.Entities
{
    /// <summary>
    /// Траты
    /// </summary>
    public class ExpenseEntity : BaseEntity
    {
        /// <summary>
        /// Id категории
        /// </summary>
        public Guid CategoryBudgetId { get; private set; }
        public CategoryBudgetEntity? CategoryBudget { get; private set; }

        /// <summary>
        /// UserId из модуля Identity
        /// </summary>
        public Guid OwnerUserId { get; private set; }

        /// <summary>
        /// Потраченная сумма
        /// </summary>
        public ExpenseAmount Amount { get; private set; }

        /// <summary>
        /// Описание
        /// </summary>
        public ExpenseDescription Description { get; private set; }

        /// <summary>
        /// Дата покупки
        /// </summary>
        public DateOnly Date { get; private set; }

        #region Конструкторы
        protected ExpenseEntity()
        {
            
        }
        protected ExpenseEntity(
            Guid categoryBudgetId,
            Guid ownerUserId,
            ExpenseDescription description,
            ExpenseAmount amount)
        {
            CategoryBudgetId = categoryBudgetId;
            OwnerUserId = ownerUserId;
            Description = description;
            Amount = amount;
            Date = DateOnly.FromDateTime(CreatedAt.Date);
        }
        #endregion

        #region DDD-методы
        public static ErrorOr<ExpenseEntity> Create(
            Guid categoryBudgetId,
            Guid ownerUserId,
            string description,
            decimal amount)
        {
            if(categoryBudgetId == Guid.Empty)
            {
                return Error.Validation(code: "Expense.CategoryId", "Не указана категория"); 
            }

            if(ownerUserId == Guid.Empty)
            {
                return Error.Validation(code: "Expense.OwnerUserId", "Не указана пользователь");
            }

            var descriptionResult = ExpenseDescription.Create(description);

            if (descriptionResult.IsError)
            {
                return descriptionResult.FirstError;
            }

            var amountResult = ExpenseAmount.Create(amount);

            if(amountResult.IsError)
            {
                return amountResult.FirstError;
            }

            return new ExpenseEntity(categoryBudgetId, ownerUserId, descriptionResult.Value, amountResult.Value);
        }

        public ErrorOr<Success> SetAmount(decimal amount)
        {
            var amountResult = ExpenseAmount.Create(amount);
            if (amountResult.IsError)
            {
                return amountResult.FirstError;
            }

            Amount = amountResult.Value;

            return Result.Success;
        }

        public ErrorOr<Success> SetDescription(string description)
        {
            var descriptionResult = ExpenseDescription.Create(description);
            if (descriptionResult.IsError)
            {
                return descriptionResult.FirstError;
            }

            Description = descriptionResult.Value;

            return Result.Success;
        }
        #endregion
    }
}
