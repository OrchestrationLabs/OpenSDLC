using OpenSDLC.Api.Health;
using OpenSDLC.Api.Projects;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProjectsModule(
    services => services.GetRequiredService<IConfiguration>().GetConnectionString(ProjectEndpoints.ConnectionName));

var app = builder.Build();

await app.Services.MigrateProjectsAsync(app.Lifetime.ApplicationStopping);

app.MapHealth();
app.MapProjects();

await app.RunAsync();
