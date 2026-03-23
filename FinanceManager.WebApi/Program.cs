using Carter;
using FinanceManager.WebApi.Extensions;
using FinanceManager.WebApi.Middlewares;
using Microsoft.EntityFrameworkCore;
using Modules.Budgets.Infrastructure.Database;
using Modules.Identities.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddEndpointsApiExplorer()
    .AddCustomSwagger()
    .AddCustomCarter()
    .AddModules(builder.Configuration)
    .AddCustomConfiguration(builder.Configuration)
    .AddExceptionHandler<ValidationExceptionHandler>()
    .AddProblemDetails()
    .AddCustomAuthentication(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BudgetDbContext>();
    await dbContext.Database.MigrateAsync().ConfigureAwait(false);

    var identityDbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    await identityDbContext.Database.MigrateAsync().ConfigureAwait(false);

    var seedService = scope.ServiceProvider.GetRequiredService<SeedService>();
    await seedService.InitData().ConfigureAwait(false);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.MapCarter();

app.Run();
