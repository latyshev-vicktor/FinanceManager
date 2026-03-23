using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Modules.Identities.Domain.Entities;
using Modules.Identities.Domain.Models;
using Modules.Identities.Infrastructure.Database;

public class SeedService(ILogger<SeedService> logger, IdentityDbContext dbContext)
{
    public async Task InitData()
    {
        logger.LogInformation("Инициализация данных IdentityModule...");

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var dbPermissions = await dbContext.Permissions.ToListAsync();

            var allPermissions = Role.All
                .SelectMany(r => r.Permissions)
                .DistinctBy(x => x.Id)
                .ToList();

            foreach (var permission in allPermissions)
            {
                if (dbPermissions.All(x => x.Id != permission.Id))
                {
                    var newPermission = new PermissionEntity(
                        permission.Name,
                        permission.Description)
                    {
                        Id = permission.Id
                    };

                    dbPermissions.Add(newPermission);
                    await dbContext.Permissions.AddAsync(newPermission);
                }
            }

            var dbRoles = await dbContext
                .Roles
                .Include(x => x.Permissions)
                .ToListAsync();

            foreach (var role in Role.All)
            {
                var savedRole = dbRoles.FirstOrDefault(x => x.Id == role.Id);

                if (savedRole is null)
                {
                    savedRole = new RoleEntity(role.Name, role.Description, role.IsDefault)
                    {
                        Id = role.Id
                    };

                    dbRoles.Add(savedRole);
                    await dbContext.Roles.AddAsync(savedRole);
                }

                foreach (var permission in role.Permissions)
                {
                    var savedPermission = dbPermissions
                        .First(x => x.Id == permission.Id);

                    savedRole.AddPermissions(savedPermission);
                }
            }

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            logger.LogInformation("Данные IdentityModule успешно инициализированы.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при сидировании данных IdentityModule");
            await transaction.RollbackAsync();
            throw;
        }
    }
}