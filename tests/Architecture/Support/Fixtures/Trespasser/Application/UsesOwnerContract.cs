using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Contracts;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;

/// <summary>Allowed. It reaches the Owner module through its contracts.</summary>
internal static class UsesOwnerContract
{
    public static Type Used => typeof(OwnerContract);
}
