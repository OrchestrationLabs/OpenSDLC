using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Contracts;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

/// <summary>Allowed. A domain type uses the domain and the contracts of its own module.</summary>
internal static class UsesOwnDomainAndContracts
{
    public static Type Contract => typeof(TrespasserContract);

    public static Type Domain => typeof(UsesFramework);
}
