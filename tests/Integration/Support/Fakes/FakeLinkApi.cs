using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using OpenSDLC.Api.Sessions;

namespace OpenSDLC.IntegrationTests.Support.Fakes;

/// <summary>Another program on a free port of this computer. It answers a request for a sign-in link with this JSON.</summary>
internal sealed class FakeLinkApi : IAsyncDisposable
{
    private readonly WebApplication _program;

    private FakeLinkApi(WebApplication program) => _program = program;

    public string Address => _program.Urls.Single();

    public static async Task<FakeLinkApi> StartAsync(string json)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var program = builder.Build();
        program.MapPost(SessionEndpoints.LinkPath, () => Results.Text(json, "application/json"));
        await program.StartAsync(TestContext.Current.CancellationToken);
        return new FakeLinkApi(program);
    }

    public ValueTask DisposeAsync() => _program.DisposeAsync();
}
