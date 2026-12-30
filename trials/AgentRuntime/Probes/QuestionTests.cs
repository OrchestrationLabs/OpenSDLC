using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 2. Raise a question and accept the matching answer once.</summary>
public sealed class QuestionTests
{
    private static readonly ModelReply[] Script = [ModelReply.Asks("Which colour?", "Red", "Blue"), ModelReply.Says("Thanks")];

    [Theory]
    [InlineData("Red")]
    [InlineData("Blue")]
    public async Task ARepeatedAnswerIsRefusedAndTheFirstOneStands(string repeated)
    {
        await using var trial = await Trial.StartAsync(Script);
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        var question = await trial.Client.WaitForRequestAsync("question", session);

        var first = await trial.Client.AnswerAsync(question, "Red");
        var second = await trial.Client.AnswerAsync(question, repeated);
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound), (first.Status, second.Status));
        Assert.Equal(2, trial.Model.Turns.Count);
        Assert.Contains("\"Which colour?\"=\"Red\"", trial.Model.Turns[1].LastContent, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnAnswerToAnotherQuestionLeavesThisOneOpen()
    {
        await using var trial = await Trial.StartAsync(Script);
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        var question = await trial.Client.WaitForRequestAsync("question", session);

        var reply = await trial.Client.AnswerAsync("que_unknown", "Red");

        Assert.Equal(HttpStatusCode.NotFound, reply.Status);
        var open = Assert.Single(await trial.Client.OpenRequestsAsync("question", session));
        Assert.Equal(question, open.GetProperty("id").GetString());
        Assert.Single(trial.Model.Turns);
    }
}
