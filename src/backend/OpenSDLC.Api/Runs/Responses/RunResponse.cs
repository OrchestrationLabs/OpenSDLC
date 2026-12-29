namespace OpenSDLC.Api.Runs.Responses;

/// <summary>A run and the stage it is in.</summary>
public sealed record RunResponse(Guid Id, string Objective, StageResponse Stage);
