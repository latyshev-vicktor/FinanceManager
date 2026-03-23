using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Identities.Domain.Entities;

namespace Modules.Identities.Infrastructure.Database.Configuration
{
    public class RoleUserConfiguration : IEntityTypeConfiguration<RoleUserEntity>
    {
        public void Configure(EntityTypeBuilder<RoleUserEntity> builder)
        {
            builder.ToTable("Role_Users");
            builder.HasKey(x => new { x.RoleId, x.UserId });
        }
    }
}
