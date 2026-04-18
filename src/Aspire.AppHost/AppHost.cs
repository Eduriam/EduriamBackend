IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresDatabaseResource> database = builder.AddPostgres("database")
    .WithPgAdmin()
    .WithDataVolume()
    .AddDatabase("eduriamdb");

builder.AddProject<Projects.Eduriam_Api>("eduriam-api")
    .WithReference(database)
    .WaitFor(database);

builder.AddProject<Projects.Eduriam_BackgroundJobs>("eduriam-background-jobs")
    .WithReference(database)
    .WithEnvironment("BackgroundJobs__ApiSecret", "local-dev-token")
    .WaitFor(database);


await builder.Build()
    .RunAsync();
