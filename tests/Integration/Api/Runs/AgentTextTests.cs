using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fakes;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.IntegrationTests.Api.Runs;

/// <summary>What the API sends of an agent's text.</summary>
public sealed class AgentTextTests(ApiFixture api)
{
    [Fact]
    public async Task HiddenCharactersArriveUnchanged()
    {
        const string objective = "Pay \u202Eeno\u202C\u200B now \U000E0041";
        await using var host = api.StartApi();
        using var client = await host.CreateSignedInClientAsync();
        var runs = new RunApi(client);

        var run = await runs.StartAsync(DemoRun.New() with { Objective = objective });
        var plan = Assert.Single(await runs.ReadAsync(run, count: 1));

        Assert.Contains(objective, plan.Text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(AgentOutputRefusal.PlanTooLong, "The plan was refused, because it is longer than 1,234 characters.")]
    [InlineData(AgentOutputRefusal.PatchTooLong, "The patch was refused, because it is longer than 1,234 characters.")]
    [InlineData(AgentOutputRefusal.QuestionTooLong, "The question was refused, because it is longer than 1,234 characters.")]
    [InlineData(AgentOutputRefusal.TooManyOutputs, "The agent was stopped, because it sent more than 1,234 questions, plans and patches in one stage.")]
    public async Task ARefusedOutputIsExplained(AgentOutputRefusal refusal, string expected)
    {
        var stage = new StageDetails(new StageRunId(Guid.NewGuid()), StageName.Planning);
        var header = new EntryHeader(Sequence: 1, DateTimeOffset.UnixEpoch, stage, IsSimulated: false);
        var conversation = new FakeConversation(new AgentStoppedEntry(header, new RefusedOutput(refusal, Limit: 1234)));
        await using var host = api.StartApi(services => services.AddSingleton<IExecutionApi>(conversation));
        using var client = await host.CreateSignedInClientAsync();
        var run = new RunResponse(Guid.NewGuid(), "Any objective", new StageResponse(stage.Id.Value, "Planning"));

        var entry = Assert.Single(await new RunApi(client).ReadAsync(run, count: 1));

        Assert.Equal(ThreadEntryKind.AgentStopped, entry.Kind);
        Assert.StartsWith(expected, entry.Text, StringComparison.Ordinal);
    }
}
