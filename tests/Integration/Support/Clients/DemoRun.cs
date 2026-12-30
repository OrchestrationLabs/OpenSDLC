using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;

namespace OpenSDLC.IntegrationTests.Support.Clients;

/// <summary>Takes a run of the offline agent to a known point of its script.</summary>
internal static class DemoRun
{
    public const int EntriesBeforeTheAnswer = 2;
    public const int EntriesOfAFinishedPlan = 5;
    public const int EntriesOfAFinishedRun = 9;

    /// <summary>The revision that the agent proposes after the answer.</summary>
    public const int FinishedRevision = 2;

    public static StartRunRequest New() => new(Guid.NewGuid(), "Send one notification per event");

    /// <summary>Starts a run and answers its question, so that its plan waits for approval.</summary>
    public static async Task<RunResponse> StartWithAFinishedPlanAsync(this RunApi runs)
    {
        var run = await runs.StartAsync(New());
        var question = (await runs.ReadAsync(run, EntriesBeforeTheAnswer))[^1].QuestionId;
        using var answer = await runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), question, "Use the event id"));
        await runs.ReadAsync(run, EntriesOfAFinishedPlan);
        return run;
    }

    /// <summary>Starts a run, approves its plan and waits for the patch.</summary>
    public static async Task<RunResponse> StartAndFinishAsync(this RunApi runs)
    {
        var run = await runs.StartWithAFinishedPlanAsync();
        using var approved = await runs.ApproveAsync(run, FinishedRevision);
        await runs.ReadAsync(run, EntriesOfAFinishedRun);
        return run;
    }
}
