using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Budgets.Domain.Entities;
using Modules.Budgets.Domain.ValueObjects;
using SharedKernel.Infrastructure.Database;

namespace Modules.Budgets.Infrastructure.Configurations
{
    public class ExpenseConfiguration : BaseConfiguration<ExpenseEntity>
    {
        protected override void Config(EntityTypeBuilder<ExpenseEntity> builder)
        {
            builder.ToTable("Expenses");
            builder.Property(x => x.OwnerUserId).IsRequired();

            builder.HasOne(x => x.CategoryBudget)
                .WithMany()
                .HasForeignKey(x => x.CategoryBudgetId)
                .OnDelete(DeleteBehavior.Restrict);

            ConfigureValueObjects(builder);

            builder.HasIndex(x => x.CategoryBudgetId);
            builder.HasIndex(x => x.OwnerUserId);
            builder.HasIndex(x => x.CreatedAt);
            builder.HasIndex(x => new { x.OwnerUserId, x.CreatedAt });
        }

        private static void ConfigureValueObjects(EntityTypeBuilder<ExpenseEntity> builder)
        {
            builder.ComplexProperty(x => x.Amount, options =>
            {
                options.Property(x => x.Value)
                    .HasColumnName("Amount")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();
            });

            builder.ComplexProperty(x => x.Description, options =>
            {
                options.Property(x => x.Value)
                    .HasColumnName("Description")
                    .HasMaxLength(ExpenseDescription.MAX_LENGTH)
                    .IsRequired();
            });
        }
    }
}
