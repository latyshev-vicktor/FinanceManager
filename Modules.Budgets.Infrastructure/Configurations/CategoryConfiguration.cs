using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Budgets.Domain.Entities;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure.Configurations
{
    public class CategoryConfiguration : BaseConfiguration<CategoryEntity>
    {
        protected override void Config(EntityTypeBuilder<CategoryEntity> builder)
        {
            builder.ToTable("Categories");

            builder.Property(x => x.OwnerUserId).IsRequired();
            builder.Property(x => x.Icon).IsRequired(false).HasMaxLength(CategoryEntity.MAX_LENGTH_ICON);
            builder.Property(x => x.Color).IsRequired(false).HasMaxLength(CategoryEntity.MAX_LENGTH_COLOR);

            var budgetPlans = builder.Metadata.FindNavigation(nameof(CategoryEntity.BudgetPlans));
            budgetPlans!.SetPropertyAccessMode(PropertyAccessMode.Field);

            var expenses = builder.Metadata.FindNavigation(nameof(CategoryEntity.Expenses));
            expenses!.SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.ComplexProperty(x => x.Name, options =>
            {
                options.Property(x => x.Value)
                    .HasColumnName("Name")
                    .HasMaxLength(CategoryName.MAX_LENGTH)
                    .IsRequired();
            });

            builder.HasIndex(x => x.OwnerUserId);
        }
    }
}
