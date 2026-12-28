using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain.ValueObjects;

namespace OpenSDLC.Modules.Projects.Domain.Entities;

/// <summary>A code repository that cards can target.</summary>
internal sealed class Project(ProjectId id, ProjectName name)
{
    public ProjectId Id { get; } = id;

    public ProjectName Name { get; } = name;
}
