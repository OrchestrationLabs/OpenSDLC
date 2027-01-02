using OpenSDLC.Api;
using OpenSDLC.Api.Health;
using OpenSDLC.Api.Projects;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Sessions;
using OpenSDLC.Api.Sessions.SignInLinks;
using OpenSDLC.Integrations.OfflineAgent;
using OpenSDLC.Modules.Execution;
using OpenSDLC.Modules.Projects;
using OpenSDLC.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

if (args.FirstOrDefault() == SignInLinkCommand.Name)
{
    return await SignInLinkCommand.RunAsync(
        builder.Configuration.Get<SignInLinkOptions>() ?? new(),
        builder.Configuration.Get<OperatorSecretOptions>() ?? new());
}

builder.AddServiceDefaults();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOperatorSession();
builder.Services.AddRequestLimits();
builder.Services.AddEmptyErrorResponses();
builder.Services.AddSingleton<EventStreamLifetime>();
builder.Services.AddOfflineAgent();
builder.Services.AddExecutionModule();
builder.Services.AddProjectsModule(
    services => services.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionNames.Database));

var app = builder.Build();

await app.Services.MigrateProjectsAsync(app.Lifetime.ApplicationStopping);

app.UseEmptyErrorResponses();
app.UseOperatorSession();
app.UseRateLimiter();

app.MapHealth();
app.MapSession();
app.MapProjects();
app.MapRuns();
app.MapRunEvents();
app.MapPlanApproval();

await app.RunAsync();
return 0;
