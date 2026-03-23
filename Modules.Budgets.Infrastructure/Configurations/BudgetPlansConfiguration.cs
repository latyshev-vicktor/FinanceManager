using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Budgets.Domain.Entities;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure.Configurations
{
    public class BudgetPlansConfiguration : BaseConfiguration<BudgetPlanEntity>
    {
        protected override void Config(EntityTypeBuilder<BudgetPlanEntity> builder)
        {
            builder.ToTable("BudgetPlans");

            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.Month).IsRequired();
            builder.Property(x => x.PlannedAmount).IsRequired();

            builder.HasOne(x => x.Category)
                .WithMany(x => x.BudgetPlans)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.CategoryId, x.Month, x.Year }).IsUnique();
        }
    }
}
