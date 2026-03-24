using static SharedKernel.Constants;

namespace Modules.Identities.Domain.Models
{
    public class Permission
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public static Permission BlockUsers { get; set; } = new Permission
        {
            Id = Guid.Parse("9e635a77-19c3-4574-8640-1be9a52e9d5a"),
            Name = Permissions.BlockUsers,
            Description = "Заброкировать пользователя системы"
        };

        public static Permission UnBlockUsers { get; set; } = new Permission
        {
            Id = Guid.Parse("5331ec82-e64b-4fb0-9839-aca45dbc5dce"),
            Name = Permissions.UnBlockUsers,
            Description = "Разблокировать пользователя системы"
        };

        public static Permission CreateCategory { get; set; } = new Permission
        {
            Id = Guid.Parse("2d8a8c9b-8d2e-4c2c-9b7b-1f6d4e5c71a1"),
            Name = Permissions.CreateCategory,
            Description = "Создать категорию"
        };

        public static Permission ReadCategory { get; set; } = new Permission
        {
            Id = Guid.Parse("b74c61f2-2b9e-47b1-a7cb-4c0b58e24f9c"),
            Name = Permissions.ReadCategory,
            Description = "Просмотреть категорию"
        };

        public static Permission UpdateCategory { get; set; } = new Permission
        {
            Id = Guid.Parse("9c7e0d21-9f35-4a59-b8f0-2e6d1a2c6c57"),
            Name = Permissions.UpdateCategory,
            Description = "Обновить категорию"
        };

        public static Permission DeleteCategory { get; set; } = new Permission
        {
            Id = Guid.Parse("f41c3b1d-3a8d-4e53-8e0d-9b9df24d3a7f"),
            Name = Permissions.DeleteCategory,
            Description = "Удалить категорию"
        };

        public static Permission CreateBudgetPeriod { get; set; } = new Permission
        {
            Id = Guid.Parse("6a1d5b0f-4f4b-45f8-b7d1-12a8a4f3c2b4"),
            Name = Permissions.CreateBudgetPeriod,
            Description = "Создать бюджетный период"
        };

        public static Permission ReadBudgetPeriod { get; set; } = new Permission
        {
            Id = Guid.Parse("3f0e6c9d-3c11-4b7a-b6c6-5b4e0c6e3f77"),
            Name = Permissions.ReadBudgetPeriod,
            Description = "Просмотреть бюджетный период"
        };

        public static Permission UpdateBudgetPeriod { get; set; } = new Permission
        {
            Id = Guid.Parse("8c1a7fbe-b0f6-4f8e-9c47-3f3a2a6f4e0c"),
            Name = Permissions.UpdateBudgetPeriod,
            Description = "Обновить бюджетный период"
        };

        public static Permission DeleteBudgetPeriod { get; set; } = new Permission
        {
            Id = Guid.Parse("c24a89b7-6e77-4c8f-9f9c-1b7d3c1d5e21"),
            Name = Permissions.DeleteBudgetPeriod,
            Description = "Удалить бюджетный период"
        };

        public static Permission CreateCategoryBudget { get; set; } = new Permission
        {
            Id = Guid.Parse("79b378d9-2354-4b70-b7ec-64fe4682b75c"),
            Name = Permissions.CreateCategoryBudget,
            Description = "Создать категорию бюджета"
        };

        public static Permission ReadCategoryBudget { get; set; } = new Permission
        {
            Id = Guid.Parse("8202d9b1-31cd-474d-ab53-39dfc991374e"),
            Name = Permissions.ReadCategoryBudget,
            Description = "Просмотреть категорию бюджета"
        };

        public static Permission UpdateCategoryBudget { get; set; } = new Permission
        {
            Id = Guid.Parse("20eca416-13a6-42ac-bee7-ecbd8d13400d"),
            Name = Permissions.UpdateCategoryBudget,
            Description = "Обновить категорию бюджета"
        };

        public static Permission DeleteCategoryBudget { get; set; } = new Permission
        {
            Id = Guid.Parse("c6e66fec-d447-432a-a684-8a8ef7a308cb"),
            Name = Permissions.DeleteCategoryBudget,
            Description = "Удалить категорию бюджета"
        };

        public static Permission CreateExpense { get; set; } = new Permission
        {
            Id = Guid.Parse("5d9e1c2a-8b3a-44f3-b91f-6a3f0b5a7e6c"),
            Name = Permissions.CreateExpense,
            Description = "Создать расход"
        };

        public static Permission ReadExpense { get; set; } = new Permission
        {
            Id = Guid.Parse("a6c4e0f7-0a8f-4d59-9d3a-7f3a6b1e2c44"),
            Name = Permissions.ReadExpense,
            Description = "Просмотреть расход"
        };

        public static Permission UpdateExpense { get; set; } = new Permission
        {
            Id = Guid.Parse("d1b9e3a7-1f2a-4b68-8e3f-2c6a0f8b7c11"),
            Name = Permissions.UpdateExpense,
            Description = "Обновить расход"
        };

        public static Permission DeleteExpense { get; set; } = new Permission
        {
            Id = Guid.Parse("7e0a1c5f-4d9b-4b1a-9f0b-3a7d8c2e6f55"),
            Name = Permissions.DeleteExpense,
            Description = "Удалить расход"
        };

        public static Permission[] All { get; set; } = 
        [
            BlockUsers, 
            UnBlockUsers,

            CreateCategory,
            UpdateCategory,
            DeleteCategory,
            ReadCategory,

            CreateBudgetPeriod,
            UpdateBudgetPeriod,
            DeleteBudgetPeriod,
            ReadBudgetPeriod,

            CreateCategoryBudget,
            UpdateCategoryBudget,
            DeleteCategoryBudget,
            ReadCategoryBudget,

            CreateExpense,
            ReadExpense,
            UpdateExpense,
            DeleteExpense,
        ];
    }
}
