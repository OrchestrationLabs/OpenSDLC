namespace OpenSDLC.Api.Projects;

/// <summary>A stored project. Serialized as <c>{"id":"…","name":"…"}</c>.</summary>
public sealed record ProjectResponse(Guid Id, string Name);
