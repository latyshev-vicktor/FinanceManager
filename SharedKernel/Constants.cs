namespace SharedKernel
{
    public class Constants
    {
        public static class Roles
        {
            public const string Admin = "admin";
            public const string SimpleUser = "simpleUser";
        }
    
        public static class Permissions
        {
            public const string BlockUsers = "blockUser";
            public const string UnBlockUsers = "unBlockUsers";

            public const string CreateCategory = "createCategory";
            public const string ReadCategory = "readCategory";
            public const string UpdateCategory = "updateCategory";
            public const string DeleteCategory = "deleteCategory";

            public const string CreateCategoryBudget = "createCategoryBudget";
            public const string ReadCategoryBudget = "readCategoryBudget";
            public const string UpdateCategoryBudget = "updateCategoryBudget";
            public const string DeleteCategoryBudget = "deleteCategoryBudget";

            public const string CreateBudgetPeriod = "createBudgetPeriod";
            public const string ReadBudgetPeriod = "readBudgetPeriod";
            public const string UpdateBudgetPeriod = "updateBudgetPeriod";
            public const string DeleteBudgetPeriod = "deleteBudgetPeriod";

            public const string CreateExpense = "createExpense";
            public const string ReadExpense = "readExpense";
            public const string UpdateExpense = "updateExpense";
            public const string DeleteExpense = "deleteExpense";
        }
    }
}
