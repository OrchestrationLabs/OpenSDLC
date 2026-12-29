using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Contracts;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.SharedKernel;

/// <summary>Deliberate violation. A shared type depends on a module.</summary>
internal static class UsesModule
{
    public static Type Used => typeof(OwnerContract);
}
