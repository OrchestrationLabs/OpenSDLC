using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain;

namespace OpenSDLC.Modules.Projects.Application;

/// <summary>Keeps projects. Infrastructure implements it.</summary>
internal interface IProjectStore
{
    Task AddAsync(Project project, CancellationToken cancellation);

    /// <summary>Returns the project, or null when none has this id.</summary>
    Task<Project?> FindAsync(ProjectId id, CancellationToken cancellation);
}
