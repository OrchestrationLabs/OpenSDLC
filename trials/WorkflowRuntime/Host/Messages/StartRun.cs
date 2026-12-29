using Wolverine.Persistence.Sagas;

namespace OpenSDLC.Trials.WorkflowRuntime.Messages;

/// <summary>Starts a run on one published workflow version.</summary>
public sealed record StartRun([property: SagaIdentity] Guid RunId, int WorkflowVersion);
