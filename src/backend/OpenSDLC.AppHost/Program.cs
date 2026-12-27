using OpenSDLC.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres(ResourceNames.Postgres)
    .WithDataVolume()
    .AddDatabase(ResourceNames.Database);

var api = builder.AddDotnetProject(ResourceNames.Api, ResourceNames.ApiProject)
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck(ResourceNames.ApiHealthPath);

builder.AddViteApp(ResourceNames.Web, ResourceNames.WebFolder)
    .WithEndpoint(ResourceNames.HttpEndpoint, endpoint => endpoint.Port = ResourceNames.WebPort)
    .WithEnvironment(ResourceNames.WebApiTarget, api.GetEndpoint(ResourceNames.HttpEndpoint))
    .WaitFor(api);

await builder.Build().RunAsync();
