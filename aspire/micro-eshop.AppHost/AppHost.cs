var builder = DistributedApplication.CreateBuilder(args);

// Backing services
var postgres = builder
    .AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var catalogDb = postgres.AddDatabase("catalogdb");

// Projects
builder.AddProject<Projects.Catalog>("Catalog").WithReference(catalogDb).WaitFor(catalogDb);

builder.Build().Run();
