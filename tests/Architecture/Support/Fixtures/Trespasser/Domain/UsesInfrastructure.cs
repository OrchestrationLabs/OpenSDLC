using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

/// <summary>Deliberate violation. A domain type depends on the infrastructure layer of its module.</summary>
internal static class UsesInfrastructure
{
    public static Type Used => typeof(TrespasserStore);
}
