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

            ConfigureValueObjects(builder);

            builder.HasOne(x => x.Category)
                .WithMany(x => x.Expenses)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.CategoryId, x.Date });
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
