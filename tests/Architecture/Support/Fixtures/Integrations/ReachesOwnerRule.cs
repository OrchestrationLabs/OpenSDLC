using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Integrations;

/// <summary>Deliberate violation. It reaches past the ports of the Owner module.</summary>
internal static class ReachesOwnerRule
{
    public static Type Used => typeof(OwnerRule);
}
