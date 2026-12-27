using OpenSDLC.Api.Health;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapHealth();

await app.RunAsync();
