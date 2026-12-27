using Microsoft.EntityFrameworkCore;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain;

namespace OpenSDLC.Modules.Projects.Infrastructure;

/// <summary>Applies the name rule and stores projects in the module's schema.</summary>
internal sealed class ProjectsApi(ProjectsDbContext database) : IProjectsApi
{
    public async Task<ProjectDetails?> AddAsync(string? name, CancellationToken cancellation)
    {
        if (ProjectName.From(name) is not { } allowed)
        {
            return null;
        }

        var project = new Project(new ProjectId(Guid.CreateVersion7()), allowed);
        database.Projects.Add(project);
        await database.SaveChangesAsync(cancellation);

        return Describe(project);
    }

    public async Task<ProjectDetails?> FindAsync(ProjectId id, CancellationToken cancellation)
    {
        var project = await database.Projects.AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.Id == id, cancellation);

        return project is null ? null : Describe(project);
    }

    private static ProjectDetails Describe(Project project) => new(project.Id, project.Name.Value);
}
