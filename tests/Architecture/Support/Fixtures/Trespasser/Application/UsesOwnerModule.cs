using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;

/// <summary>Deliberate violation. Only the host may use the registration class of a module.</summary>
internal static class UsesOwnerModule
{
    public static Type Used => typeof(OwnerModule);
}
