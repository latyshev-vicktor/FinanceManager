using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Identities.Domain.Entities;
using Modules.Identities.Domain.ValueObjects;
using SharedKernel.Infrastructure.Database;

namespace Modules.Identities.Infrastructure.Database.Configuration
{
    public class UserConfiguration : BaseConfiguration<UserEntity>
    {
        protected override void Config(EntityTypeBuilder<UserEntity> builder)
        {
            builder.ToTable("Users");
            builder.Property(x => x.UserName).IsRequired();

            builder.HasMany(x => x.Roles)
                .WithMany(x => x.Users)
                .UsingEntity<RoleUserEntity>(x => 
                    x.HasOne(ru => ru.Role)
                     .WithMany()
                     .HasForeignKey(ru => ru.RoleId),

                    x => x.HasOne(ru => ru.User)
                     .WithMany()
                     .HasForeignKey(ru => ru.UserId),
                    x =>
                    {
                        x.HasKey(ru => new { ru.RoleId, ru.UserId,});
                    });

            builder
                .Navigation(x => x.Roles)
                .HasField("_roles")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            ConfigureValueObjects(builder);
        }

        private void ConfigureValueObjects(EntityTypeBuilder<UserEntity> builder)
        {
            builder.ComplexProperty(x => x.FullName, options =>
            {
                options.IsRequired()
                       .Property(x => x.FirstName)
                       .IsRequired()
                       .HasColumnName(nameof(FullName.FirstName));

                options.Property(x => x.LastName)
                       .IsRequired()
                       .HasColumnName(nameof(FullName.LastName));
            });

            builder.ComplexProperty(x => x.Email, options =>
            {
                options.IsRequired()
                       .Property(x => x.Value)
                       .IsRequired()
                       .HasColumnName(nameof(UserEntity.Email));
            });
        }
    }
}
