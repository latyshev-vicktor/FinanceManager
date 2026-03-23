using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Identities.Domain.Entities;

namespace Modules.Identities.Infrastructure.Database.Configuration
{
    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermissionEntity>
    {
        public void Configure(EntityTypeBuilder<RolePermissionEntity> builder)
        {
            builder.ToTable("Role_Permissions");
            builder.HasKey(rp => new { rp.RoleId, rp.PermissionId });
        }
    }
}
