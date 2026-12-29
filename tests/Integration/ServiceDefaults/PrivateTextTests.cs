using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenSDLC.Api.Projects;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Streams;
using OpenSDLC.IntegrationTests.Support.Telemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace OpenSDLC.IntegrationTests.ServiceDefaults;

/// <summary>Records every log line, down to the most detailed level, and every span while a person writes marked text.</summary>
public sealed class PrivateTextTests(ApiFixture api)
{
    private const string Marker = "PRIVATE-MARKER";
    private const int EntriesBeforeTheAnswer = 2;
    private const int EntriesOfAFinishedStage = 6;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task WhatAPersonWritesReachesNoLogAndNoTrace()
    {
        using var logs = new LogRecorder();
        using var spans = new SpanRecorder();
        await using var host = Start(logs, spans);
        using var client = host.CreateClient();

        await PostAsync(client, ProjectEndpoints.Path, $"{{\"name\":\"{Marker}\"}}");
        await PostAsync(client, RunEndpoints.Path, $"{{\"id\":\"{Marker}\"}}");
        await PostAsync(client, RunEndpoints.Path, $"{{{Marker}");
        var run = await HoldAConversationAsync(client);
        host.Services.GetRequiredService<TracerProvider>().ForceFlush();

        Assert.Contains(logs.Lines, line => line.Contains("INSERT INTO projects", StringComparison.Ordinal));
        Assert.Contains(logs.Lines, line => line.Contains($"RequestPath={RunEndpoints.Path}/{run}", StringComparison.Ordinal));
        Assert.Contains(spans.Lines, line => line.Contains("INSERT INTO projects", StringComparison.Ordinal));
        Assert.DoesNotContain(logs.Lines.Concat(spans.Lines), line => line.Contains(Marker, StringComparison.Ordinal));
    }

    private WebApplicationFactory<Program> Start(LogRecorder logs, SpanRecorder spans) => api.StartApi(services =>
    {
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace));
        services.ConfigureOpenTelemetryLoggerProvider(logging => logging.AddProcessor(logs));
        services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddProcessor(spans));
    });

    /// <summary>Starts a run, writes a note, answers the question and waits for the end of the stage.</summary>
    private static async Task<Guid> HoldAConversationAsync(HttpClient client)
    {
        var start = new StartRunRequest(Guid.NewGuid(), Marker);
        using var started = await client.PostAsJsonAsync(Relative(RunEndpoints.Path), start, Token);
        var run = (await started.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<RunResponse>(Token))!;
        var question = (await ReadAsync(client, run, EntriesBeforeTheAnswer))[^1].QuestionId;

        await SendAsync(client, run, questionId: null);
        await SendAsync(client, run, question);
        var thread = await ReadAsync(client, run, EntriesOfAFinishedStage);

        Assert.Equal(ThreadEntryKind.StageFinished, thread[^1].Kind);
        return run.Id;
    }

    private static async Task SendAsync(HttpClient client, RunResponse run, Guid? questionId)
    {
        var path = $"{RunEndpoints.Path}/{run.Id}/stages/{run.Stage.Id}/messages";
        var message = new SendMessageRequest(Guid.NewGuid(), questionId, Marker);
        using var response = await client.PostAsJsonAsync(Relative(path), message, Token);
        response.EnsureSuccessStatusCode();
    }

    private static async Task<IReadOnlyList<ThreadEntryResponse>> ReadAsync(HttpClient client, RunResponse run, int count)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, Relative($"{RunEndpoints.Path}/{run.Id}/events"));
        return [.. (await RunEventReader.ReadAsync(client, request, count, Token)).Select(one => one.Data)];
    }

    private static async Task PostAsync(HttpClient client, string path, string json)
    {
        using var body = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(Relative(path), body, Token);
    }

    private static Uri Relative(string path) => new(path, UriKind.Relative);
}
