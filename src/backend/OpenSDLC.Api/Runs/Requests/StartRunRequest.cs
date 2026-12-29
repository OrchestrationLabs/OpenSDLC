using System.Text.Json.Serialization;

namespace OpenSDLC.Api.Runs.Requests;

/// <summary>Body of the request that starts a run. The client chooses the id and repeats it on a retry.</summary>
public sealed record StartRunRequest([property: JsonRequired] Guid Id, string? Objective);
