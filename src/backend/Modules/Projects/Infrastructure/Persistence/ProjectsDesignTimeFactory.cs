using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OpenSDLC.Modules.Projects.Infrastructure.Persistence;

/// <summary>Lets <c>dotnet ef</c> build the context. It creates migrations and never connects.</summary>
internal sealed class ProjectsDesignTimeFactory : IDesignTimeDbContextFactory<ProjectsDbContext>
{
    private const string DesignTimeConnection = "Host=design-time";

    public ProjectsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ProjectsDbContext>();
        ProjectsDbOptions.Configure(options, DesignTimeConnection);

        return new ProjectsDbContext(options.Options);
    }
}
