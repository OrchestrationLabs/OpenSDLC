using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 8. Repeat an operation whose answer was lost.</summary>
public sealed class RepeatTests
{
    private const string Work = "Synthetic work";
    private const int Starts = 5;

    /// <param name="interrupted">Whether the server crashes during the work or after it.</param>
    /// <param name="turns">How many paid requests the work causes in the end.</param>
    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 2)]
    public async Task ARepeatAfterACrashDoesInterruptedWorkAgain(bool interrupted, int turns)
    {
        var gap = interrupted ? TimeSpan.FromSeconds(5) : TimeSpan.Zero;
        await using var trial = await Trial.StartAsync(ModelReply.Says("one ", "two") with { Gap = gap }, ModelReply.Says("Again"));
        var session = await trial.Client.CreateSessionAsync();
        var input = new { messageID = "msg_operation1", parts = new[] { new { id = "prt_operation1", type = "text", text = Work } } };
        await trial.Client.PostAsync($"/session/{session}/prompt_async", input);
        await Wait.UntilAsync("the model replies", () => trial.Model.Turns.Count == 1);
        await (interrupted ? Wait.ForAsync(TimeSpan.FromSeconds(1)) : trial.Client.WaitForIdleAsync(session));
        await trial.Server.CrashAsync();
        await trial.RestartServerAsync();

        var repeated = await trial.Client.PostAsync($"/session/{session}/prompt_async", input);
        await trial.Client.WaitForIdleAsync(session, agentMessages: turns);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Equal(HttpStatusCode.NoContent, repeated.Status);
        Assert.Equal(turns, trial.Model.Turns.Count);
        Assert.Equal(Work, (await trial.Client.MessagesAsync(session)).Single(one => !one.IsFromAgent).Text);
    }

    [Fact]
    public async Task StartsOfOneOperationAtTheSameMomentCreateASessionEach()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));
        var operation = new { title = "Probe", metadata = new { operation = "operation-1" } };

        var sessions = await Task.WhenAll(Enumerable.Range(1, Starts).Select(_ => trial.Client.CreateSessionAsync(operation)));

        Assert.Equal(Starts, sessions.Distinct().Count());
    }
}
