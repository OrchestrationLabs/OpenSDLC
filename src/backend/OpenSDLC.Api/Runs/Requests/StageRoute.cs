namespace OpenSDLC.Api.Runs.Requests;

/// <summary>The stage a message is for.</summary>
internal sealed record StageRoute(Guid Id, Guid StageRunId);
