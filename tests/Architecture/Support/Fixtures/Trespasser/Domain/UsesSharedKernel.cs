using OpenSDLC.ArchitectureTests.Support.Fixtures.SharedKernel;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

/// <summary>Allowed. A domain type uses a type that several modules share.</summary>
internal static class UsesSharedKernel
{
    public static Type Used => typeof(SharedValue);
}
