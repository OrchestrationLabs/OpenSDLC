namespace OpenSDLC.Api.Runs.Requests;

/// <summary>The stage a message or an approval is for.</summary>
internal sealed record StageRoute(Guid Id, Guid StageRunId);
