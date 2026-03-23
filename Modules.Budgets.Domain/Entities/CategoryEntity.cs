using ErrorOr;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Models;

namespace Modules.Budgets.Domain.Entities
{
    public class CategoryEntity : BaseEntity
    {
        public const int MAX_LENGTH_ICON = 50;
        public const int MAX_LENGTH_COLOR = 20;

        /// <summary>
        /// UserId из модуля Identity
        /// </summary>
        public Guid OwnerUserId { get;  }
        public CategoryName Name { get; private set;  }

        /// <summary>
        /// Иконка
        /// </summary>
        public string? Icon { get; private set; }

        /// <summary>
        /// Цвет в hex
        /// </summary>
        public string? Color { get; private set; }

        private readonly List<BudgetPlanEntity> _budgetPlans = [];
        public IReadOnlyList<BudgetPlanEntity> BudgetPlans => _budgetPlans;

        private readonly List<ExpenseEntity> _expenses = [];
        public IReadOnlyList<ExpenseEntity> Expenses => _expenses;

        #region Конструктор
        protected CategoryEntity()
        {
            
        }

        protected CategoryEntity(
            Guid userId,
            CategoryName name,
            string? icon,
            string? color = "#FFFFFF")
        {
            OwnerUserId = userId;
            Name = name;
            Icon = icon;
            Color = color;
        }

        #endregion

        #region DDD-методы
        public static ErrorOr<CategoryEntity> Create(
            Guid userId,
            string name,
            string? icon,
            string? color)
        {
            if(userId == Guid.Empty)
            {
                return Error.Validation(code: "Category.OwnerUserId", "Пользователь не может быть пустым");
            }

            var nameResult = CategoryName.Create(name);

            if (nameResult.IsError)
            {
                return nameResult.FirstError;
            }

            return new CategoryEntity(userId, nameResult.Value, icon, color);
        }

        public void SetColor(string? color)
        {
            Color = color;
        }

        public void SetIcon(string? icon)
        {
            Icon = icon;
        }

        public ErrorOr<Success> SetName(string name)
        {
            var nameResult = CategoryName.Create(name);
            if(nameResult.IsError)
                return nameResult.FirstError;

            Name = nameResult.Value;

            return Result.Success;
        }

        #endregion
    }
}
