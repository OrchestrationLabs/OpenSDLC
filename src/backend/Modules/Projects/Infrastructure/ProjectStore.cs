using Microsoft.EntityFrameworkCore;
using OpenSDLC.Modules.Projects.Application;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain;

namespace OpenSDLC.Modules.Projects.Infrastructure;

/// <summary>Keeps projects in the module's schema.</summary>
internal sealed class ProjectStore(ProjectsDbContext database) : IProjectStore
{
    public async Task AddAsync(Project project, CancellationToken cancellation)
    {
        database.Projects.Add(project);
        await database.SaveChangesAsync(cancellation);
    }

    public Task<Project?> FindAsync(ProjectId id, CancellationToken cancellation) =>
        database.Projects.AsNoTracking().SingleOrDefaultAsync(candidate => candidate.Id == id, cancellation);
}
