using Wolverine.Persistence.Sagas;

namespace OpenSDLC.Trials.WorkflowRuntime.Messages;

/// <summary>Gives one agent its part of a stage attempt.</summary>
public sealed record StartAssignment([property: SagaIdentity] Guid RunId, Guid Attempt, int Agent, string Column);
