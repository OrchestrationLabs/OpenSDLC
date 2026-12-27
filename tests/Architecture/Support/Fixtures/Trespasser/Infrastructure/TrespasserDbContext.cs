using Microsoft.EntityFrameworkCore;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;

/// <summary>Maps one table in its own schema and one in the Owner schema.</summary>
internal sealed class TrespasserDbContext(DbContextOptions<TrespasserDbContext> options) : DbContext(options)
{
    public const string OwnSchema = "trespasser";

    public const string OwnerSchema = "owner";

    public const string StolenTable = "stolen_rows";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OwnRow>().ToTable("own_rows", OwnSchema);
        modelBuilder.Entity<StolenRow>().ToTable(StolenTable, OwnerSchema);
    }
}
