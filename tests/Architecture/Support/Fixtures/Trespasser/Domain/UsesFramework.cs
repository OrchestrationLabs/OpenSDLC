using Microsoft.Extensions.Logging;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

/// <summary>Deliberate violation. A domain type depends on a framework type.</summary>
internal static class UsesFramework
{
    public static Type Used => typeof(ILogger);
}
