using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Identities.Domain.Entities;
using SharedKernel.Infrastructure.Database;

namespace Modules.Identities.Infrastructure.Database.Configuration
{
    public class PermissionConfiguration : BaseConfiguration<PermissionEntity>
    {
        protected override void Config(EntityTypeBuilder<PermissionEntity> builder)
        {
            builder.ToTable("Permissions");
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.HasIndex(x => x.Name).IsUnique();
        }
    }
}
