using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 3. Send input while the agent works.</summary>
public sealed class MidSessionInputTests
{
    private const string Input = "Use the other file";

    [Fact]
    public async Task InputDuringAReplyWaitsForItsEndAndThenStartsATurn()
    {
        var slow = ModelReply.Says("one ", "two ", "three") with { Gap = TimeSpan.FromMilliseconds(400) };
        await using var trial = await Trial.StartAsync(slow, ModelReply.Says("Understood"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await Wait.UntilAsync("the model replies", () => trial.Model.Turns.Count == 1);

        var accepted = await trial.Client.PromptAsync(session, Input);
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);

        Assert.Equal(HttpStatusCode.NoContent, accepted.Status);
        Assert.Equal("one two three", (await trial.Client.MessagesAsync(session)).First(one => one.IsFromAgent).Text);
        Assert.False(trial.Model.Turns[0].Contains(Input));
        Assert.Equal(["system", "user", "assistant", "user"], trial.Model.Turns[1].Roles);
    }

    [Fact]
    public async Task InputDuringACommandReachesTheModelRightAfterThatCommand()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs("sleep 1; echo finished"), ModelReply.Says("Understood"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", session), "once");

        await trial.Client.PromptAsync(session, Input);
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);

        Assert.Equal(["system", "user", "assistant", "tool", "user"], trial.Model.Turns[1].Roles);
        Assert.Equal(Input, trial.Model.Turns[1].LastContent);
        Assert.True(trial.Model.Turns[1].Contains("finished"));
    }

    [Fact]
    public async Task InputSentAgainWithTheSameIdsIsStoredAndWorkedOnOnce()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("one ", "two") with { Gap = TimeSpan.FromMilliseconds(400) });
        var session = await trial.Client.CreateSessionAsync();
        var input = new { messageID = "msg_operation1", parts = new[] { new { id = "prt_operation1", type = "text", text = Input } } };

        await trial.Client.PostAsync($"/session/{session}/prompt_async", input);
        await Wait.UntilAsync("the model replies", () => trial.Model.Turns.Count == 1);
        await trial.Client.PostAsync($"/session/{session}/prompt_async", input);
        await trial.Client.WaitForIdleAsync(session);
        await trial.Client.PostAsync($"/session/{session}/prompt_async", input);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Single(trial.Model.Turns);
        Assert.Equal(Input, (await trial.Client.MessagesAsync(session)).Single(one => !one.IsFromAgent).Text);
    }
}
