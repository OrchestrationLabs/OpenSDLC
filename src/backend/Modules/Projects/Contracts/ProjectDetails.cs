namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>A stored project as other modules and the host see it.</summary>
public sealed record ProjectDetails(ProjectId Id, string Name);
