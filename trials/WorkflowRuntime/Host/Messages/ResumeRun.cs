using Wolverine.Persistence.Sagas;

namespace OpenSDLC.Trials.WorkflowRuntime.Messages;

/// <summary>A person's decision to continue a paused run.</summary>
public sealed record ResumeRun([property: SagaIdentity] Guid RunId);
