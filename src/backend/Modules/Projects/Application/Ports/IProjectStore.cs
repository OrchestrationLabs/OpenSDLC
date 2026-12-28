using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain.Entities;

namespace OpenSDLC.Modules.Projects.Application.Ports;

/// <summary>Keeps projects. Infrastructure implements it.</summary>
internal interface IProjectStore
{
    Task AddAsync(Project project, CancellationToken cancellation);

    /// <summary>Returns the project, or null when none has this id.</summary>
    Task<Project?> FindAsync(ProjectId id, CancellationToken cancellation);
}
