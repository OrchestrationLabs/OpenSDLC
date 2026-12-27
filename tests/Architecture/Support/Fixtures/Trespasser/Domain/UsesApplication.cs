using OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Application;

namespace OpenSDLC.ArchitectureTests.Support.Fixtures.Trespasser.Domain;

/// <summary>Deliberate violation. A domain type depends on the application layer of its module.</summary>
internal static class UsesApplication
{
    public static Type Used => typeof(UsesOwnerContract);
}
