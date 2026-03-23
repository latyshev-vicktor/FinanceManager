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
        public Guid CategoryId { get; private set; }
        public CategoryEntity? Category { get; private set; }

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
        public DateTimeOffset Date { get; private set; }

        protected ExpenseEntity()
        {
            
        }
        protected ExpenseEntity(
            Guid categoryId,
            Guid ownerUserId,
            ExpenseDescription description,
            ExpenseAmount amount)
        {
            CategoryId = categoryId;
            OwnerUserId = ownerUserId;
            Description = description;
            Amount = amount;
        }

        public static ErrorOr<ExpenseEntity> Create(
            Guid categoryId,
            Guid ownerUserId,
            string description,
            decimal amount)
        {
            if(categoryId == Guid.Empty)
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

            return new ExpenseEntity(categoryId, ownerUserId, descriptionResult.Value, amountResult.Value);
        }
    }
}
