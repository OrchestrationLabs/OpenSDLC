namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>The module's entry point. The host and other modules add and find projects through it.</summary>
public interface IProjectsApi
{
    /// <summary>Adds a project. Returns null when the name is not allowed.</summary>
    Task<ProjectDetails?> AddAsync(string? name, CancellationToken cancellation);

    /// <summary>Returns the project, or null when none has this id.</summary>
    Task<ProjectDetails?> FindAsync(ProjectId id, CancellationToken cancellation);
}
