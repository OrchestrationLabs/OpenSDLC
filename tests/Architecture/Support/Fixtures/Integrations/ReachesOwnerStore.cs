using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Application.Ports;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Integrations;

/// <summary>Deliberate violation. It uses a port that the Owner module implements itself.</summary>
internal static class ReachesOwnerStore
{
    public static Type Used => typeof(IOwnerStore);
}
