using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 6. Shorten a long session.</summary>
public sealed class ShorteningTests
{
    private const string Assignment = "ASSIGNMENT-7: rename the greeting.";
    private const string Plan = "APPROVED-PLAN-R2: change one line.";

    private static readonly ModelReply NearlyFull = ModelReply.Says("Long reply") with
    {
        Usage = new ModelUsage(Prompt: ServerConfiguration.ContextLimit - 2_000, Completion: 20, Cached: 0),
    };

    [Fact]
    public async Task TheAssignmentAndThePlanAreGoneUnlessTheSummaryRepeatsThem()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Started"), NearlyFull, ModelReply.Says("Later"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, $"{Assignment} {Plan}");
        await trial.Client.WaitForIdleAsync(session);
        await trial.Client.PromptAsync(session, "Second step");
        await Wait.UntilAsync("OpenCode continued by itself", () => trial.Model.Turns.Count == 3);

        var summary = trial.Model.Requests.Single(request => request.Tools.Count == 0);
        var next = trial.Model.Turns[2];

        Assert.True(summary.Contains(Assignment) && summary.Contains(Plan));
        Assert.True(next.Contains(FakeModelServer.Summary));
        Assert.False(next.Contains(Assignment) || next.Contains(Plan) || next.Contains("Second step"));
        Assert.Contains(await trial.Client.MessagesAsync(session), message => message.Text == $"{Assignment} {Plan}");
    }

    [Fact]
    public async Task APlanInAnInstructionsFileSurvives()
    {
        var setup = new ServerSetup { Instructions = Plan };
        await using var trial = await Trial.StartAsync(setup, ModelReply.Says("Started"), NearlyFull, ModelReply.Says("Later"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, Assignment);
        await trial.Client.WaitForIdleAsync(session);
        await trial.Client.PromptAsync(session, "Second step");
        await Wait.UntilAsync("OpenCode continued by itself", () => trial.Model.Turns.Count == 3);

        Assert.True(trial.Model.Turns[2].Contains(Plan));
        Assert.False(trial.Model.Turns[2].Contains(Assignment));
    }

    [Fact]
    public async Task WithShorteningTurnedOffTheNextRequestStillHoldsEverything()
    {
        await using var trial = await Trial.StartAsync(new ServerSetup { Shortens = false }, NearlyFull);
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, $"{Assignment} {Plan}");
        await trial.Client.WaitForIdleAsync(session);
        await trial.Client.PromptAsync(session, "Second step");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Equal(2, trial.Model.Requests.Count);
        Assert.True(trial.Model.Turns[1].Contains(Assignment) && trial.Model.Turns[1].Contains(Plan));
    }
}
