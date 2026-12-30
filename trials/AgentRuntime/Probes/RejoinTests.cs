using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 8. Rejoin a session by its ID.</summary>
public sealed class RejoinTests
{
    [Fact]
    public async Task ANewClientFindsTheSameSessionStillAtWork()
    {
        var slow = ModelReply.Says("one ", "two ", "three") with { Gap = TimeSpan.FromMilliseconds(500) };
        await using var trial = await Trial.StartAsync(slow);
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await Wait.UntilAsync("the model replies", () => trial.Model.Turns.Count == 1);

        trial.RestartClient();

        Assert.True(await trial.Client.IsBusyAsync(session));
        await trial.Client.WaitForIdleAsync(session);
        Assert.Equal("one two three", (await trial.Client.MessagesAsync(session))[^1].Text);
        Assert.Single(trial.Model.Turns);
    }

    [Fact]
    public async Task ASessionIsFoundByTheOperationInItsMetadata()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));
        var session = await trial.Client.CreateSessionAsync(new { title = "Probe", metadata = new { operation = "operation-1" } });
        await trial.Client.CreateSessionAsync();
        await trial.Server.CrashAsync();
        await trial.RestartServerAsync();

        var found = (await trial.Client.GetAsync("/session")).Json.EnumerateArray().Where(one =>
            one.TryGetProperty("metadata", out var metadata) && metadata.GetProperty("operation").GetString() == "operation-1");

        Assert.Equal(session, Assert.Single(found).GetProperty("id").GetString());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AfterAServerRestartInterruptedWorkLooksIdleAndHasNoEnd(bool crashes)
    {
        await using var trial = await Trial.StartAsync(
            ModelReply.Says("one ", "two") with { Gap = TimeSpan.FromSeconds(5) }, ModelReply.Says("Continued"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await Wait.UntilAsync("the model replies", () => trial.Model.Turns.Count == 1);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));
        await StopAsync(trial, crashes);
        await trial.RestartServerAsync();
        await Wait.ForAsync(TimeSpan.FromSeconds(2));

        var interrupted = (await trial.Client.MessagesAsync(session))[^1];
        Assert.False(await trial.Client.IsBusyAsync(session));
        Assert.Equal((true, null, null), (interrupted.IsFromAgent, interrupted.Finish, interrupted.Error));
        Assert.Equal((false, ""), (interrupted.HasEndTime, interrupted.Text));
        Assert.Single(trial.Model.Turns);

        await trial.Client.PromptAsync(session, "Continue");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);
        Assert.True(trial.Model.Turns[1].Contains("Synthetic work"));
    }

    [Fact]
    public async Task AnOpenQuestionIsLostWhenTheServerRestarts()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Asks("Which colour?", "Red"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        var question = await trial.Client.WaitForRequestAsync("question", session);
        await trial.Server.CrashAsync();
        await trial.RestartServerAsync();

        var answer = await trial.Client.AnswerAsync(question, "Red");

        Assert.Empty(await trial.Client.OpenRequestsAsync("question", session));
        Assert.Equal(HttpStatusCode.NotFound, answer.Status);
        Assert.Equal("running", (await trial.Client.MessagesAsync(session))[^1].ToolState.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ACommandOutlivesTheServerAndStillChangesFiles(bool crashes)
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs("echo $$ > shell.pid; sleep 5; echo late > late.txt"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", session), "once");
        await AgentProcess.ReadIdAsync(trial.Workspace.PathOf("shell.pid"));
        await StopAsync(trial, crashes);
        await trial.RestartServerAsync();

        Assert.False(await trial.Client.IsBusyAsync(session));
        Assert.False(File.Exists(trial.Workspace.PathOf("late.txt")));
        await Wait.UntilAsync("the command wrote its file", () => File.Exists(trial.Workspace.PathOf("late.txt")));
    }

    private static Task StopAsync(Trial trial, bool crashes) =>
        crashes ? trial.Server.CrashAsync() : trial.Server.TerminateAsync();
}
