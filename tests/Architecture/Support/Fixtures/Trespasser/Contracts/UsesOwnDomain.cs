using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Contracts;

/// <summary>Deliberate violation. A contract depends on the domain of its own module.</summary>
internal static class UsesOwnDomain
{
    public static Type Used => typeof(UsesFramework);
}
