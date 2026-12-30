using System.Net;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fakes;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Sessions;

/// <summary>The scenarios of the one-time sign-in link in <c>openspec/changes/authenticate-local-operator</c>.</summary>
public sealed class OneTimeLinkTests(ApiFixture api)
{
    private const int AttemptsPerMinute = 5;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AFreshLinkStartsASessionThatMayWrite()
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();

        using var signedIn = await client.SignInWithCodeAsync(await client.CreateCodeAsync());

        await client.UseTokenOfAsync(signedIn);
        Assert.NotEqual(Guid.Empty, (await new RunApi(client).StartAsync(DemoRun.New())).Id);
    }

    [Theory]
    [InlineData(null, OperatorClients.OwnOrigin)]
    [InlineData("", OperatorClients.OwnOrigin)]
    [InlineData("wrong", OperatorClients.OwnOrigin)]
    [InlineData(ApiFixture.Secret, "http://attacker.example")]
    [InlineData(ApiFixture.Secret, null)]
    public async Task NoLinkIsGivenWithoutTheSecretOrTheOwnOrigin(string? secret, string? origin)
    {
        await using var host = api.StartApi();
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Add(OperatorClients.OriginHeader, origin is null ? [] : [origin]);

        using var response = await client.AskForLinkAsync(secret);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.DoesNotContain("code", await response.Content.ReadAsStringAsync(Token), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>A link works for two minutes.</summary>
    [Theory]
    [InlineData(119, HttpStatusCode.OK)]
    [InlineData(120, HttpStatusCode.Forbidden)]
    public async Task ALinkExpires(int secondsLater, HttpStatusCode expected)
    {
        var clock = new ManualClock();
        await using var host = api.StartApi(services => services.AddSingleton<TimeProvider>(clock));
        using var client = host.CreatePageClient();
        var code = await client.CreateCodeAsync();

        clock.Advance(TimeSpan.FromSeconds(secondsLater));
        using var response = await client.SignInWithCodeAsync(code);

        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("wrong")]
    [InlineData(ApiFixture.Secret)]
    public async Task AWrongCodeOpensNoSessionAndSpendsNoLink(string wrong)
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();
        using var beforeAnyLink = await client.SignInWithCodeAsync(wrong);
        var code = await client.CreateCodeAsync();

        using var refused = await client.SignInWithCodeAsync(wrong);
        using var signedIn = await client.SignInWithCodeAsync(code);

        Assert.Equal(
            (HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.OK),
            (beforeAnyLink.StatusCode, refused.StatusCode, signedIn.StatusCode));
        Assert.False(refused.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task ANewLinkReplacesTheOneBefore()
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();
        var older = await client.CreateCodeAsync();
        var newer = await client.CreateCodeAsync();

        using var refused = await client.SignInWithCodeAsync(older);
        using var signedIn = await client.SignInWithCodeAsync(newer);

        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.OK), (refused.StatusCode, signedIn.StatusCode));
    }

    [Fact]
    public async Task ALinkOpensOneSessionWhenItIsUsedSeveralTimesAtTheSameMoment()
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();
        var code = await client.CreateCodeAsync();
        var browsers = Enumerable.Range(1, AttemptsPerMinute - 1).Select(_ => host.CreatePageClient()).ToList();

        var responses = await Task.WhenAll(browsers.Select(browser => browser.SignInWithCodeAsync(code)));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Equal(browsers.Count - 1, responses.Count(response => response.StatusCode == HttpStatusCode.Forbidden));
    }

    [Fact]
    public async Task ARestartEndsAnUnusedLink()
    {
        string code;
        await using (var first = api.StartApi())
        {
            using var client = first.CreatePageClient();
            code = await client.CreateCodeAsync();
        }

        await using var second = api.StartApi();
        using var page = second.CreatePageClient();
        using var refused = await page.SignInWithCodeAsync(code);

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    [Fact]
    public async Task SecretsCodesAndLinksCountTowardsOneLimit()
    {
        await using var host = api.StartApi();
        using var client = host.CreatePageClient();
        var code = await client.CreateCodeAsync();
        for (var attempt = 1; attempt < AttemptsPerMinute; attempt++)
        {
            using var wrong = attempt % 2 == 0 ? await client.SignInAsync("wrong") : await client.AskForLinkAsync("wrong");
            Assert.Equal(HttpStatusCode.Forbidden, wrong.StatusCode);
        }

        using var link = await client.AskForLinkAsync();
        using var signIn = await client.SignInWithCodeAsync(code);

        Assert.Equal(
            (HttpStatusCode.TooManyRequests, HttpStatusCode.TooManyRequests), (link.StatusCode, signIn.StatusCode));
    }
}
