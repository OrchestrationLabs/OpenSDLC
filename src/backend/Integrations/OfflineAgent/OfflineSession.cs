using System.Diagnostics;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Integrations.OfflineAgent;

/// <summary>One attempt of the offline agent. It accepts one answer and one ending.</summary>
internal sealed class OfflineSession
{
    private readonly Lock _gate = new();
    private readonly AttemptEvents _events = new();
    private readonly QuestionId _question = new(Guid.NewGuid());
    private bool _isAnswered;

    public OfflineSession(AgentAssignment assignment)
    {
        Assignment = assignment;
        Begin();
    }

    public AgentAssignment Assignment { get; }

    private OperationId Operation => Assignment.Operation;

    public IAsyncEnumerable<AgentEvent> ReadEventsAsync(CancellationToken cancellation) =>
        _events.ReadAsync(cancellation);

    public AnswerOutcome Answer(AgentAnswer answer)
    {
        lock (_gate)
        {
            if (Assignment is not PlanAssignment || answer.Question != _question)
            {
                return AnswerOutcome.NoOpenQuestion;
            }

            if (_isAnswered)
            {
                return AnswerOutcome.AlreadyAnswered;
            }

            if (_events.HasEnded)
            {
                return AnswerOutcome.NoOpenQuestion;
            }

            _isAnswered = true;
            ProposePlan(OfflineScript.RevisedPlan(Assignment.Objective, answer.Text), revision: 2);
            Complete();
            return AnswerOutcome.Accepted;
        }
    }

    public CancelOutcome Cancel()
    {
        lock (_gate)
        {
            if (_events.HasEnded)
            {
                return CancelOutcome.AlreadyEnded;
            }

            _events.Append(sequence => new WorkCancelled(Operation, sequence, IsSimulated: true));
            return CancelOutcome.Stopped;
        }
    }

    private void Begin()
    {
        switch (Assignment)
        {
            case PlanAssignment:
                ProposePlan(OfflineScript.FirstPlan(Assignment.Objective), revision: 1);
                _events.Append(sequence => new QuestionAsked(
                    Operation, sequence, IsSimulated: true, _question, OfflineScript.Question));
                break;
            case PatchAssignment:
                _events.Append(sequence => new PatchProposed(
                    Operation, sequence, IsSimulated: true, OfflineScript.Patch));
                Complete();
                break;
            default:
                throw new UnreachableException($"The script has no part for {Assignment.GetType().Name}.");
        }
    }

    private void ProposePlan(string text, int revision) =>
        _events.Append(sequence => new PlanProposed(Operation, sequence, IsSimulated: true, revision, text));

    private void Complete() =>
        _events.Append(sequence => new WorkCompleted(Operation, sequence, IsSimulated: true));
}
