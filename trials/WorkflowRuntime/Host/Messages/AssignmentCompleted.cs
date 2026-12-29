using Wolverine.Persistence.Sagas;

namespace OpenSDLC.Trials.WorkflowRuntime.Messages;

/// <summary>One agent's result for a stage attempt.</summary>
public sealed record AssignmentCompleted([property: SagaIdentity] Guid RunId, Guid Attempt, int Agent, string Result);
