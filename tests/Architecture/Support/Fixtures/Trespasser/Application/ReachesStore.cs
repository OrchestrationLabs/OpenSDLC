using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;

/// <summary>Deliberate violation. An application type depends on the infrastructure of its module.</summary>
internal static class ReachesStore
{
    public static Type Used => typeof(TrespasserStore);
}
