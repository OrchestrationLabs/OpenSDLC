using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>The module's entry point. The host and other modules add and find projects through it.</summary>
public interface IProjectsApi
{
    /// <summary>The longest name a project may have.</summary>
    int MaxNameLength { get; }

    /// <summary>Adds a project, or says why it was refused.</summary>
    Task<Result<ProjectDetails, AddProjectRefusal>> AddAsync(string? name, CancellationToken cancellation);

    /// <summary>Returns the project, or null when none has this id.</summary>
    Task<ProjectDetails?> FindAsync(ProjectId id, CancellationToken cancellation);
}
