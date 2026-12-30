using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 5. Abort, and find out what really stopped.</summary>
public sealed class AbortTests(ITestOutputHelper output)
{
    private const string Aborted = "MessageAbortedError";
    private const string Completed = "completed";
    private const string Stopped = "aborted";
    private const string Both = "completed and aborted";
    private const int Rounds = 30;

    [Fact]
    public async Task AnAbortEndsTheShellAndItsChildAndNoFurtherTurnStarts()
    {
        await using var trial = await Trial.StartAsync(
            ModelReply.Runs("echo $$ > shell.pid; sleep 300 & echo $! > child.pid; wait"));
        var session = await StartCommandAsync(trial);
        var shell = await AgentProcess.ReadIdAsync(trial.Workspace.PathOf("shell.pid"));
        var child = await AgentProcess.ReadIdAsync(trial.Workspace.PathOf("child.pid"));
        Assert.True(AgentProcess.IsRunning(shell) && AgentProcess.IsRunning(child));

        var reply = await trial.Client.AbortAsync(session);
        await Wait.UntilAsync("both processes ended", () => !AgentProcess.IsRunning(shell) && !AgentProcess.IsRunning(child));
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Equal((HttpStatusCode.OK, "true"), (reply.Status, reply.Text));
        Assert.False(await trial.Client.IsBusyAsync(session));
        Assert.Equal(Aborted, (await trial.Client.MessagesAsync(session))[^1].Error);
        Assert.Single(trial.Model.Turns);
    }

    [Fact]
    public async Task AnAbortReturnsBeforeAStubbornChildHasEnded()
    {
        await using var trial = await Trial.StartAsync(
            ModelReply.Runs("trap '' TERM; sleep 300 & echo $! > child.pid; wait"));
        var session = await StartCommandAsync(trial);
        var child = await AgentProcess.ReadIdAsync(trial.Workspace.PathOf("child.pid"));

        var reply = await trial.Client.AbortAsync(session);
        var aliveAfterReply = AgentProcess.IsRunning(child);
        await Wait.UntilAsync("the child ended", () => !AgentProcess.IsRunning(child));

        Assert.Equal((HttpStatusCode.OK, true), (reply.Status, aliveAfterReply));
    }

    [Fact]
    public async Task AChildInItsOwnProcessGroupSurvivesTheAbort()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs(
            "setsid sh -c 'echo $$ > escaped.pid; exec sleep 300' > /dev/null 2>&1 & echo $$ > shell.pid; wait"));
        var session = await StartCommandAsync(trial);
        var shell = await AgentProcess.ReadIdAsync(trial.Workspace.PathOf("shell.pid"));
        var escaped = await AgentProcess.ReadIdAsync(trial.Workspace.PathOf("escaped.pid"));

        var reply = await trial.Client.AbortAsync(session);
        await Wait.UntilAsync("the shell ended", () => !AgentProcess.IsRunning(shell));
        await Wait.ForAsync(TimeSpan.FromSeconds(6));

        Assert.Equal((HttpStatusCode.OK, "true"), (reply.Status, reply.Text));
        Assert.True(AgentProcess.IsRunning(escaped));
    }

    [Fact]
    public async Task AnAbortSaysTrueForASessionThatDoesNotExist()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));

        var reply = await trial.Client.AbortAsync("ses_unknown");

        Assert.Equal((HttpStatusCode.OK, "true"), (reply.Status, reply.Text));
    }

    [Fact]
    public async Task AQuestionStaysOpenAfterTheAbortAndItsAnswerIsAcceptedInVain()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Asks("Which colour?", "Red"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        var question = await trial.Client.WaitForRequestAsync("question", session);
        await trial.Client.AbortAsync(session);
        await trial.Client.WaitForIdleAsync(session);

        var stillOpen = await trial.Client.OpenRequestsAsync("question", session);
        var answer = await trial.Client.AnswerAsync(question, "Red");
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Single(stillOpen);
        Assert.Equal((HttpStatusCode.OK, "true"), (answer.Status, answer.Text));
        Assert.Equal(Aborted, (await trial.Client.MessagesAsync(session))[^1].Error);
        Assert.Single(trial.Model.Turns);
    }

    /// <summary>The third ending is a finished reply that also carries the abort error.</summary>
    [Fact]
    public async Task ARaceWithCompletionHasThreeEndingsAndTheReplyIsAlwaysTrue()
    {
        var endings = Enumerable.Range(0, Rounds).Select(_ => new TaskCompletionSource()).ToArray();
        await using var trial = await Trial.StartAsync(
            [.. endings.Select(ending => ModelReply.Says("Done") with { Ending = ending })]);
        var results = new List<string>();

        for (var round = 0; round < Rounds; round++)
        {
            var session = await trial.Client.CreateSessionAsync();
            await trial.Client.PromptAsync(session, "Synthetic work");
            await endings[round].Task;
            await Wait.ForAsync(TimeSpan.FromMilliseconds(round));
            results.Add(await AbortAndReadAsync(trial, session));
        }

        output.WriteLine(string.Join(", ", results.CountBy(result => result).Select(pair => $"{pair.Key}: {pair.Value}")));
        Assert.All(results, result => Assert.True(result is Completed or Stopped or Both, result));
    }

    /// <summary>Aborts and says how the message ended, or shows both fields when it knows no such ending.</summary>
    private static async Task<string> AbortAndReadAsync(Trial trial, string session)
    {
        var reply = await trial.Client.AbortAsync(session);
        Assert.Equal((HttpStatusCode.OK, "true"), (reply.Status, reply.Text));
        await trial.Client.WaitForIdleAsync(session);
        var before = (await trial.Client.MessagesAsync(session))[^1];
        await Wait.ForAsync(TimeSpan.FromMilliseconds(200));
        var after = (await trial.Client.MessagesAsync(session))[^1];
        Assert.Equal((before.Finish, before.Error), (after.Finish, after.Error));
        Assert.True(after.Finish is null || after.Text == "Done", after.Text);

        return (after.Finish, after.Error) switch
        {
            ("stop", null) => Completed,
            (null, Aborted) => Stopped,
            ("stop", Aborted) => Both,
            _ => $"finish {after.Finish ?? "none"} with error {after.Error ?? "none"}",
        };
    }

    private static async Task<string> StartCommandAsync(Trial trial)
    {
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", session), "once");
        return session;
    }
}
