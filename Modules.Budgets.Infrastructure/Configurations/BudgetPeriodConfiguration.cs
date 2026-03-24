using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Budgets.Domain.Entities;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure.Configurations
{
    public class BudgetPeriodConfiguration : BaseConfiguration<BudgetPeriodEntity>
    {
        protected override void Config(EntityTypeBuilder<BudgetPeriodEntity> builder)
        {
            builder.ToTable("BudgetPeriods");

            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.Month).IsRequired();

            builder.HasIndex(x => x.OwnedUserId);
            builder.HasIndex(x => new { x.OwnedUserId, x.Month, x.Year }).IsUnique();
        }
    }
}
