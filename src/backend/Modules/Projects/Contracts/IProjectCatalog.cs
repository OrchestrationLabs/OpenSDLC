namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>Stores projects and finds them again.</summary>
public interface IProjectCatalog
{
    /// <summary>Adds a project. Returns null when the name is not allowed.</summary>
    Task<ProjectDetails?> AddAsync(string? name, CancellationToken cancellation);

    /// <summary>Returns the project, or null when none has this id.</summary>
    Task<ProjectDetails?> FindAsync(ProjectId id, CancellationToken cancellation);
}
