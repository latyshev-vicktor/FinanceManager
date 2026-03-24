using static SharedKernel.Constants;

namespace Modules.Identities.Domain.Models
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsDefault { get; set; } = false;
        public List<Permission> Permissions { get; set; } = [];

        public static Role Admin { get; set; } = new Role
        {
            Id = Guid.Parse("32255d9d-b2c0-47b3-8b40-3dc9db6ca511"),
            Name = Roles.Admin,
            Description = "Администратор системы",
            IsDefault = true,
            Permissions = [.. Permission.All]
        };

        public static Role SimpleUser { get; set; } = new Role
        {
            Id = Guid.Parse("2be44257-0b82-435e-8ae2-bb7c3287ea99"),
            Name = Roles.SimpleUser,
            Description = "Пользователь системы (обычый)",
            IsDefault = true,
            Permissions = 
            [
                Permission.CreateBudgetPeriod,
                Permission.UpdateBudgetPeriod,
                Permission.DeleteBudgetPeriod,
                Permission.ReadBudgetPeriod,

                Permission.CreateCategory,
                Permission.UpdateCategory,
                Permission.DeleteCategory,
                Permission.ReadCategory,

                Permission.CreateCategoryBudget,
                Permission.UpdateCategoryBudget,
                Permission.DeleteCategoryBudget,
                Permission.ReadCategoryBudget,

                Permission.CreateExpense,
                Permission.UpdateExpense,
                Permission.DeleteExpense,
                Permission.ReadExpense,
            ]
        };

        public static Role[] All { get; set; } = [Admin, SimpleUser];
    }
}
