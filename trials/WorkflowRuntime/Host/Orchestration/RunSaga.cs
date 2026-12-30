using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;
using Wolverine;
using Wolverine.ErrorHandling;

namespace OpenSDLC.Trials.WorkflowRuntime.Orchestration;

/// <summary>The one saga for every workflow. It reads the pinned version and leaves each decision to the domain.</summary>
public sealed class RunSaga : Saga
{
    public Guid Id { get; set; }

    public RunProgress Progress { get; set; } = new();

    public static async Task<(RunSaga, OutgoingMessages)> StartAsync(
        StartRun command, IWorkflowStore workflows, TimeProvider clock, CancellationToken cancellation)
    {
        var workflow = await workflows.ReadAsync(command.WorkflowVersion, cancellation);
        var (progress, start) = RunProgress.Begin(workflow, clock.GetUtcNow());
        var saga = new RunSaga { Id = command.RunId, Progress = progress };
        return (saga, saga.Send(start));
    }

    public async Task<OutgoingMessages> HandleAsync(
        AssignmentCompleted reply, IWorkflowStore workflows, TimeProvider clock, CancellationToken cancellation)
    {
        var workflow = await workflows.ReadAsync(Progress.WorkflowVersion, cancellation);
        var result = new AgentResult(reply.Attempt, reply.Agent, reply.Result);
        return Send(Progress.Complete(result, workflow, clock.GetUtcNow()));
    }

    public async Task<OutgoingMessages> HandleAsync(
        ResumeRun command, IWorkflowStore workflows, TimeProvider clock, CancellationToken cancellation)
    {
        var workflow = await workflows.ReadAsync(Progress.WorkflowVersion, cancellation);
        return Send(Progress.Resume(command.Attempt, workflow, clock.GetUtcNow()));
    }

    public void Handle(StageTimeout timeout, TimeProvider clock) =>
        Progress.Pause(timeout.Attempt, $"Reached its timeout of {timeout.Delay}.", clock.GetUtcNow());

    public void Handle(Fault<StartAssignment> fault, TimeProvider clock) =>
        Progress.Pause(fault.Message.Attempt, Reason(fault), clock.GetUtcNow());

    public void Handle(Fault<AssignmentCompleted> fault, TimeProvider clock) =>
        Progress.Pause(fault.Message.Attempt, Reason(fault), clock.GetUtcNow());

    public void Handle(Fault<StageTimeout> fault, TimeProvider clock) =>
        Progress.Pause(fault.Message.Attempt, Reason(fault), clock.GetUtcNow());

    public void Handle(Fault<ResumeRun> fault, TimeProvider clock) =>
        Progress.Pause(fault.Message.Attempt, Reason(fault), clock.GetUtcNow());

    /// <summary>Names the failure by its type. An exception's message may hold private text.</summary>
    private static string Reason<T>(Fault<T> fault)
        where T : class =>
        $"{typeof(T).Name} failed {fault.Attempts} times with {fault.Exception.Type}.";

    private OutgoingMessages Send(StageStart? start)
    {
        var messages = new OutgoingMessages();

        if (start is null)
        {
            return messages;
        }

        for (var agent = 1; agent <= start.Agents; agent++)
        {
            messages.Add(new StartAssignment(Id, start.Attempt, agent, start.Column));
        }

        messages.Add(new StageTimeout(Id, start.Attempt, start.Timeout));
        return messages;
    }
}
