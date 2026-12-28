using OpenSDLC.Api;
using OpenSDLC.Api.Health;
using OpenSDLC.Api.Projects;
using OpenSDLC.Integrations.OfflineAgent;
using OpenSDLC.Modules.Projects;
using OpenSDLC.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOfflineAgent();
builder.Services.AddProjectsModule(
    services => services.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionNames.Database));

var app = builder.Build();

await app.Services.MigrateProjectsAsync(app.Lifetime.ApplicationStopping);

app.MapHealth();
app.MapProjects();

await app.RunAsync();
