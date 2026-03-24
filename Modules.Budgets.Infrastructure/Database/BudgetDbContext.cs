using Microsoft.EntityFrameworkCore;
using Modules.Budgets.Domain.Entities;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure.Database
{
    public class BudgetDbContext(DbContextOptions<BudgetDbContext> options) : DbContext(options)
    {
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<BudgetPeriodEntity> BudgetPeriods { get; set; }
        public DbSet<ExpenseEntity> Expenses { get; set; }
        public DbSet<CategoryBudgetEntity> CategoryBudgets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema(SchemaConstant.BudgetSchema);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BudgetDbContext).Assembly);
        }
    }
}
