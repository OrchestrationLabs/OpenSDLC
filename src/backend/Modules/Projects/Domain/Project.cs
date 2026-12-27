using OpenSDLC.Modules.Projects.Contracts;

namespace OpenSDLC.Modules.Projects.Domain;

/// <summary>A repository that cards can target. Internal so that other modules cannot reach it.</summary>
internal sealed class Project(ProjectId id, ProjectName name)
{
    public ProjectId Id { get; } = id;

    public ProjectName Name { get; } = name;
}
