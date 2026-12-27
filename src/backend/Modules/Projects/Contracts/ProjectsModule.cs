using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Modules.Projects.Infrastructure;

namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>Registers the Projects module in the host.</summary>
public static class ProjectsModule
{
    /// <summary>The longest project name the module stores.</summary>
    public const int MaxNameLength = Domain.ProjectName.MaxLength;

    /// <summary>Adds the module. The connection string is read when the database is first used.</summary>
    public static IServiceCollection AddProjectsModule(
        this IServiceCollection services,
        Func<IServiceProvider, string?> connectionString)
    {
        services.AddDbContext<ProjectsDbContext>(
            (provider, options) => ProjectsDatabase.Configure(options, connectionString(provider)));
        services.AddScoped<IProjectCatalog, ProjectCatalog>();
        return services;
    }

    /// <summary>Applies the pending migrations of the module's own schema.</summary>
    public static async Task MigrateProjectsAsync(this IServiceProvider services, CancellationToken cancellation)
    {
        await using var scope = services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ProjectsDbContext>().Database;
        await database.MigrateAsync(cancellation);
    }
}
