var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.FinanceManager_Api>("financemanager-api");

builder.Build().Run();
