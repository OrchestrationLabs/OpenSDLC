using Wolverine;
using Wolverine.Persistence.Sagas;

namespace OpenSDLC.Trials.WorkflowRuntime.Messages;

/// <summary>Arrives when a stage attempt has waited its full time.</summary>
public sealed record StageTimeout([property: SagaIdentity] Guid RunId, Guid Attempt, TimeSpan Delay) : TimeoutMessage(Delay);
