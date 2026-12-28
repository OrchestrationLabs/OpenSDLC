using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Domain;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class PublicSurfaceTests
{
    [Fact]
    public void OnlyTheContractsAndTheRegistrationClassOfAModuleArePublic() =>
        Violations.AssertNone(ProductionModules.Rules().UnexpectedPublicTypes());

    [Fact]
    public void APublicTypeThatIsNeitherAContractNorTheRegistrationClassIsReported() =>
        Assert.Equal(
            [$"{typeof(PublicRule).FullName}", $"{typeof(OwnerSetup).FullName}"],
            FixtureModules.Rules().UnexpectedPublicTypes());
}
