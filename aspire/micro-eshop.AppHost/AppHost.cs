var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Catalog>("Catalog");

builder.Build().Run();
