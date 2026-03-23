using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Identities.Domain.Entities;
using SharedKernel.Infrastructure.Database;

namespace Modules.Identities.Infrastructure.Database.Configuration
{
    public class RoleConfiguration : BaseConfiguration<RoleEntity>
    {
        protected override void Config(EntityTypeBuilder<RoleEntity> builder)
        {
            builder.ToTable("Roles");

            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.IsDefault).HasDefaultValue(false);

            builder.HasMany(x => x.Permissions)
                .WithMany(x => x.Roles)
                .UsingEntity<RolePermissionEntity>(x =>
                    x.HasOne(x => x.Permission)
                    .WithMany()
                    .HasForeignKey(x => x.PermissionId),

                    x => x.HasOne(x => x.Role)
                    .WithMany()
                    .HasForeignKey(x => x.RoleId),

                    x => x.HasKey(x => new { x.RoleId, x.PermissionId })
                );

            ConfigureNavigationColletion(builder);
        }

        private void ConfigureNavigationColletion(EntityTypeBuilder<RoleEntity> builder)
        {
            builder
                .Navigation(x => x.Permissions)
                .HasField("_permissions")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder
                .Navigation(x => x.Users)!
                .HasField("_users")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
