using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Models;

namespace SharedKernel.Infrastructure.Database
{
    public abstract class BaseConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
        where TEntity : BaseEntity
    {
        protected abstract void Config(EntityTypeBuilder<TEntity> builder);

        public void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.IsDeleted).HasDefaultValue(false);
            builder.Property(x => x.DateledDate).IsRequired(false).HasDefaultValue(null);
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.HasQueryFilter(x => !x.IsDeleted);

            Config(builder);
        }
    }
}
