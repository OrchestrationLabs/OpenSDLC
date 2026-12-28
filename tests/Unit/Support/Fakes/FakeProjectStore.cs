using OpenSDLC.Modules.Projects.Application.Ports;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain.Entities;

namespace OpenSDLC.UnitTests.Support.Fakes;

/// <summary>Keeps projects in memory and shows what was stored.</summary>
internal sealed class FakeProjectStore : IProjectStore
{
    public List<Project> Stored { get; } = [];

    public Task AddAsync(Project project, CancellationToken cancellation)
    {
        Stored.Add(project);
        return Task.CompletedTask;
    }

    public Task<Project?> FindAsync(ProjectId id, CancellationToken cancellation) =>
        Task.FromResult(Stored.SingleOrDefault(project => project.Id == id));
}
