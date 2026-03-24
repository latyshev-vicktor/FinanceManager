using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Budgets.Domain.Entities;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure.Configurations
{
    public class CategoryBudgetConfiguration : BaseConfiguration<CategoryBudgetEntity>
    {
        protected override void Config(EntityTypeBuilder<CategoryBudgetEntity> builder)
        {
            builder.ToTable("CategoryBudgets");
            builder.Property(x => x.PlannedAmount).HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.BudgetPeriod)
                .WithMany()
                .HasForeignKey(x => x.BudgetPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.BudgetPeriodId, x.CategoryId }).IsUnique();
            builder.HasIndex(x => x.BudgetPeriodId);
        }
    }
}
