using Microsoft.EntityFrameworkCore;

namespace OpenSDLC.Modules.Projects.Infrastructure.Persistence;

/// <summary>Points the module's context at PostgreSQL. Run time and design time share it.</summary>
internal static class ProjectsDbOptions
{
    public static void Configure(DbContextOptionsBuilder options, string? connectionString) =>
        options.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable(ProjectsSchema.MigrationsTable, ProjectsSchema.Name));
}
