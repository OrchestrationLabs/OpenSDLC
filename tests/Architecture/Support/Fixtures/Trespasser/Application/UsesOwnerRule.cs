using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;

/// <summary>Deliberate violation. It reaches past the contracts of the Owner module.</summary>
internal static class UsesOwnerRule
{
    public static Type Used => typeof(OwnerRule);
}
