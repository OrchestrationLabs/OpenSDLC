using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenSDLC.Api.Projects;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Api.Sessions;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Telemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace OpenSDLC.IntegrationTests.ServiceDefaults;

/// <summary>
/// Records every log line, down to the most detailed level, and every span while a person signs in and writes marked text.
/// </summary>
public sealed class PrivateTextTests(ApiFixture api)
{
    private const string Marker = "PRIVATE-MARKER";
    private const int EntriesBeforeTheAnswer = 2;
    private const int EntriesOfAFinishedStage = 6;
    private const int EntriesOfAFinishedRun = 10;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task NoPrivateTextSecretCookieOrTokenReachesALogOrATrace()
    {
        using var logs = new LogRecorder();
        using var spans = new SpanRecorder();
        await using var host = Start(logs, spans);
        using var client = host.CreatePageClient();
        using var signedIn = await client.SignInAsync();
        var token = await client.UseTokenOfAsync(signedIn);
        string[] privateTexts = [Marker, ApiFixture.Secret, token, .. CookiesOf(signedIn)];

        await PostAsync(client, SessionEndpoints.Path, $"{{\"secret\":\"{Marker}\"}}");
        await PostAsync(client, SessionEndpoints.Path, $"{{{Marker}");
        await PostAsync(client, ProjectEndpoints.Path, $"{{\"name\":\"{Marker}\"}}");
        await PostAsync(client, RunEndpoints.Path, $"{{\"id\":\"{Marker}\"}}");
        await PostAsync(client, RunEndpoints.Path, $"{{{Marker}");
        var run = await HoldAConversationAsync(new RunApi(client));
        host.Services.GetRequiredService<TracerProvider>().ForceFlush();

        Assert.Contains(logs.Lines, line => line.Contains("INSERT INTO projects", StringComparison.Ordinal));
        Assert.Contains(logs.Lines, line => line.Contains($"RequestPath={RunEndpoints.Path}/{run}", StringComparison.Ordinal));
        Assert.Contains(spans.Lines, line => line.Contains("INSERT INTO projects", StringComparison.Ordinal));
        AssertHoldsNone(logs.Lines.Concat(spans.Lines), privateTexts);
    }

    /// <summary>A test of its own, because the API takes five attempts a minute.</summary>
    [Fact]
    public async Task NoCodeOfASignInLinkReachesALogATraceOrARefusal()
    {
        using var logs = new LogRecorder();
        using var spans = new SpanRecorder();
        await using var host = Start(logs, spans);
        using var client = host.CreatePageClient();
        var code = await client.CreateCodeAsync();
        using var signedIn = await client.SignInWithCodeAsync(code);
        string[] privateTexts = [Marker, ApiFixture.Secret, code];

        using var used = await client.SignInWithCodeAsync(code);
        using var wrong = await client.SignInWithCodeAsync(Marker);
        using var noLink = await client.AskForLinkAsync(Marker);
        host.Services.GetRequiredService<TracerProvider>().ForceFlush();

        Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
        HttpResponseMessage[] refusals = [used, wrong, noLink];
        Assert.All(refusals, refusal => Assert.Equal(HttpStatusCode.Forbidden, refusal.StatusCode));
        var bodies = await Task.WhenAll(refusals.Select(refusal => refusal.Content.ReadAsStringAsync(Token)));
        Assert.Contains(logs.Lines, line => line.Contains(SessionEndpoints.LinkPath, StringComparison.Ordinal));
        Assert.Contains(spans.Lines, line => line.Contains(SessionEndpoints.LinkPath, StringComparison.Ordinal));
        AssertHoldsNone(logs.Lines.Concat(spans.Lines).Concat(bodies), privateTexts);
    }

    private static void AssertHoldsNone(IEnumerable<string> lines, string[] privateTexts) =>
        Assert.DoesNotContain(lines, line => privateTexts.Any(text => line.Contains(text, StringComparison.Ordinal)));

    /// <summary>The values of the session cookie and the CSRF cookie.</summary>
    private static IEnumerable<string> CookiesOf(HttpResponseMessage signedIn) =>
        signedIn.Headers.GetValues("Set-Cookie").Select(cookie => cookie.Split(';')[0].Split('=', 2)[1]);

    private WebApplicationFactory<Program> Start(LogRecorder logs, SpanRecorder spans) => api.StartApi(services =>
    {
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace));
        services.ConfigureOpenTelemetryLoggerProvider(logging => logging.AddProcessor(logs));
        services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddProcessor(spans));
    });

    /// <summary>Starts a run, writes a note, answers the question, approves the plan and waits for the patch.</summary>
    private static async Task<Guid> HoldAConversationAsync(RunApi runs)
    {
        var run = await runs.StartAsync(new StartRunRequest(Guid.NewGuid(), Marker));
        var question = (await runs.ReadAsync(run, EntriesBeforeTheAnswer))[^1].QuestionId;

        using var note = await runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), QuestionId: null, Marker));
        using var answer = await runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), question, Marker));
        await runs.ReadAsync(run, EntriesOfAFinishedStage);
        using var approval = await runs.ApproveAsync(run, revision: 2);
        var thread = await runs.ReadAsync(run, EntriesOfAFinishedRun);

        Assert.Contains(thread, entry => entry.Kind == ThreadEntryKind.Patch);
        return run.Id;
    }

    private static async Task PostAsync(HttpClient client, string path, string json)
    {
        using var body = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(RunApi.Relative(path), body, Token);
    }
}
