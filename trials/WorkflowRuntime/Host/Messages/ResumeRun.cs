using Wolverine.Persistence.Sagas;

namespace OpenSDLC.Trials.WorkflowRuntime.Messages;

/// <summary>A person's decision to continue a run that paused in this attempt.</summary>
public sealed record ResumeRun([property: SagaIdentity] Guid RunId, Guid Attempt);
