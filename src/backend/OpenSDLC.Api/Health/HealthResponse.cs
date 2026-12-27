namespace OpenSDLC.Api.Health;

/// <summary>Body of the health endpoint. Serialized as <c>{"status":"healthy"}</c>.</summary>
public sealed record HealthResponse(string Status);
