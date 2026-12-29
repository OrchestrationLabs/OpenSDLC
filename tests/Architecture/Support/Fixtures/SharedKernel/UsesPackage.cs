using Microsoft.Extensions.Logging;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.SharedKernel;

/// <summary>Deliberate violation. A shared type depends on a framework type.</summary>
internal static class UsesPackage
{
    public static Type Used => typeof(ILogger);
}
