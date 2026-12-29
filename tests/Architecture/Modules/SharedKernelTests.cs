using Microsoft.Extensions.Logging;
using OpenSDLC.ArchitectureTests.Support.Fixtures;
using OpenSDLC.ArchitectureTests.Support.Fixtures.Owner.Contracts;
using OpenSDLC.ArchitectureTests.Support.Fixtures.SharedKernel;
using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.Modules;

public sealed class SharedKernelTests
{
    [Fact]
    public void TheSharedKernelUsesNoModuleAndNoFramework() =>
        Violations.AssertNone(ProductionModules.Rules().OuterReferencesInSharedKernel());

    [Fact]
    public void AModuleOrAFrameworkTypeInTheSharedKernelIsReported() =>
        Assert.Equal(
            [
                $"{typeof(UsesModule).FullName} -> {typeof(OwnerContract).FullName}",
                $"{typeof(UsesPackage).FullName} -> {typeof(ILogger).FullName}",
            ],
            FixtureModules.Rules().OuterReferencesInSharedKernel());
}
