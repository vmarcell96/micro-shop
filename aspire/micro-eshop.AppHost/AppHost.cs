var builder = DistributedApplication.CreateBuilder(args);

// Backing services
var postgres = builder
    .AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var catalogDb = postgres.AddDatabase("catalogdb");

var cache = builder
    .AddRedis("cache")
    .WithRedisInsight()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Projects
builder.AddProject<Projects.Catalog>("Catalog").WithReference(catalogDb).WaitFor(catalogDb);
builder.AddProject<Projects.Basket>("Basket").WithReference(cache).WaitFor(cache);

builder.Build().Run();
