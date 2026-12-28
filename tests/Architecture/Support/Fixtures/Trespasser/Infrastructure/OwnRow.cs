namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;

/// <summary>A row the Trespasser fixture module keeps in its own schema.</summary>
internal sealed class OwnRow
{
    public int Id { get; set; }

    public string? Label { get; set; }

    public string? Note { get; set; }
}
