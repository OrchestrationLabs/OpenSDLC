using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Api.Sessions;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fakes;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Sessions;

public sealed class SessionEndpointsTests(ApiFixture api)
{
    private const int AttemptsPerMinute = 5;

    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public void ThePathsAndTheHeaderAreTheOnesTheUiAndTheCommandUse() =>
        Assert.Equal(
            ("/session", "/session/link", OperatorClients.CsrfHeader),
            (SessionEndpoints.Path, SessionEndpoints.LinkPath, SessionEndpoints.CsrfHeader));

    [Fact]
    public async Task TheSessionCookieIsForThisSiteOnlyAndHiddenFromScripts()
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();

        using var response = await client.SignInAsync();

        var cookies = response.EnsureSuccessStatusCode().Headers.GetValues("Set-Cookie").ToList();
        Assert.Contains(cookies, cookie => cookie.StartsWith("opensdlc.session=", StringComparison.Ordinal));
        Assert.All(cookies, cookie =>
        {
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("expires", cookie, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("wrong")]
    [InlineData(ApiFixture.Secret + "0")]
    public async Task AWrongSecretOpensNoSession(string? secret)
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();

        using var response = await client.SignInAsync(secret);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task RepeatedAttemptsAreLimitedButNotByAnotherSite()
    {
        await using var host = api.StartApi();
        using var foreign = host.CreateClient();
        foreign.DefaultRequestHeaders.Add(OperatorClients.OriginHeader, "http://attacker.example");
        using var client = host.CreatePageClient();

        for (var attempt = 0; attempt < AttemptsPerMinute; attempt++)
        {
            using var other = await foreign.SignInAsync();
            using var wrong = await client.SignInAsync("wrong");
            Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (other.StatusCode, wrong.StatusCode));
        }

        using var limited = await client.SignInAsync();
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.Equal("application/problem+json", limited.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task SigningInAgainKeepsTheSessionAndItsTokens()
    {
        await using var host = api.StartApi();
        using var client = await host.CreateSignedInClientAsync();

        using var again = await client.SignInAsync();

        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        using var signedOut = await client.DeleteAsync(OperatorClients.Session, Token);
        Assert.Equal(HttpStatusCode.NoContent, signedOut.StatusCode);
    }

    [Fact]
    public async Task AReloadedPageGetsATokenForItsOpenSession()
    {
        await using var host = api.StartApi();
        using var client = await host.CreateSignedInClientAsync();

        using var session = await client.GetAsync(OperatorClients.Session, Token);
        await client.UseTokenOfAsync(session);
        var run = await new RunApi(client).StartAsync(DemoRun.New());

        Assert.NotEqual(Guid.Empty, run.Id);
    }

    [Fact]
    public async Task AnExpiredSessionClosesItsStreamsAndIsRefused()
    {
        var clock = new ManualClock();
        await using var host = api.StartApi(services => services.AddSingleton<TimeProvider>(clock));
        using var client = await host.CreateSignedInClientAsync();
        var runs = new RunApi(client);
        var run = await runs.StartWithAFinishedPlanAsync();
        var stream = runs.FollowAsync(run).CountAsync(Token).AsTask();
        clock.Advance(SessionLifetime - TimeSpan.FromSeconds(1));
        Assert.Equal(run, await runs.FindAsync(run));

        clock.Advance(TimeSpan.FromSeconds(2));

        Assert.Equal(DemoRun.EntriesOfAFinishedPlan, await stream.WaitAsync(TimeSpan.FromSeconds(10), Token));
        using var refused = await client.GetAsync(OperatorClients.Session, Token);
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
    }
}
