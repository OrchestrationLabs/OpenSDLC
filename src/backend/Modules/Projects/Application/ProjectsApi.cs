using OpenSDLC.Modules.Projects.Application.Ports;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain.Entities;
using OpenSDLC.Modules.Projects.Domain.ValueObjects;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Projects.Application;

/// <summary>Adds and finds projects. It applies the name rule and leaves storage to the store.</summary>
internal sealed class ProjectsApi(IProjectStore store) : IProjectsApi
{
    public int MaxNameLength => ProjectName.MaxLength;

    public async Task<Result<ProjectDetails, AddProjectRefusal>> AddAsync(string? name, CancellationToken cancellation)
    {
        if (ProjectName.From(name) is not { } allowed)
        {
            return AddProjectRefusal.NameNotAllowed;
        }

        var project = new Project(new ProjectId(Guid.CreateVersion7()), allowed);
        await store.AddAsync(project, cancellation);

        return Describe(project);
    }

    public async Task<ProjectDetails?> FindAsync(ProjectId id, CancellationToken cancellation) =>
        await store.FindAsync(id, cancellation) is { } project ? Describe(project) : null;

    private static ProjectDetails Describe(Project project) => new(project.Id, project.Name.Value);
}
