using OpenSDLC.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres(LocalStack.Postgres)
    .WithDataVolume()
    .AddDatabase(LocalStack.Database);

var api = builder.AddDotnetProject(LocalStack.Api, LocalStack.ApiProject)
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck(LocalStack.ApiHealthPath);

builder.AddViteApp(LocalStack.Web, LocalStack.WebFolder)
    .WithEndpoint(LocalStack.HttpEndpoint, endpoint => endpoint.Port = LocalStack.WebPort)
    .WithEnvironment(LocalStack.WebApiTarget, api.GetEndpoint(LocalStack.HttpEndpoint))
    .WaitFor(api);

await builder.Build().RunAsync();
