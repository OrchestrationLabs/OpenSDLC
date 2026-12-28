using OpenSDLC.ArchitectureTests.Support.Fixtures.Integrations;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Infrastructure;

/// <summary>Deliberate violation. A module depends on an integration.</summary>
internal static class UsesIntegration
{
    public static Type Used => typeof(PortAdapter);
}
