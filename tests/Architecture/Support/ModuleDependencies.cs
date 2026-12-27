using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;
using ArchUnitNET.Loader;
using Assembly = System.Reflection.Assembly;

namespace OpenSDLC.ArchitectureTests.Support;

/// <summary>
/// Finds type references that break the module rules of ADR 0014.
/// A module is every type under one root namespace.
/// </summary>
internal sealed class ModuleDependencies(Architecture architecture, IReadOnlyCollection<string> moduleRoots)
{
    public static ModuleDependencies Load(IEnumerable<Assembly> assemblies, IReadOnlyCollection<string> moduleRoots) =>
        new(new ArchLoader().LoadAssemblies([.. assemblies]).Build(), moduleRoots);

    /// <summary>A module may use another module only through its contracts.</summary>
    public IReadOnlyList<string> ReferencesPastContracts() => Describe(IsPastContracts);

    /// <summary>A domain may use only the base class library and module types.</summary>
    public IReadOnlyList<string> FrameworkReferencesInDomain() => Describe(IsFrameworkReferenceInDomain);

    private IReadOnlyList<string> Describe(Func<ITypeDependency, bool> breaksRule) =>
    [
        .. architecture.Types
            .SelectMany(type => type.Dependencies)
            .Where(breaksRule)
            .Select(dependency => $"{dependency.Origin.FullName} -> {dependency.Target.FullName}")
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal),
    ];

    private bool IsPastContracts(ITypeDependency dependency)
    {
        var target = ModuleOf(dependency.Target);

        return target is not null
            && ModuleOf(dependency.Origin) is { } origin
            && !origin.Equals(target, StringComparison.Ordinal)
            && !IsInLayer(dependency.Target, target, ModuleLayers.Contracts);
    }

    private bool IsFrameworkReferenceInDomain(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is { } origin
        && IsInLayer(dependency.Origin, origin, ModuleLayers.Domain)
        && ModuleOf(dependency.Target) is null
        && !Namespaces.IsWithin(dependency.Target.Namespace.FullName, Namespaces.BaseClassLibrary);

    private string? ModuleOf(IType type) =>
        moduleRoots.FirstOrDefault(root => Namespaces.IsWithin(type.Namespace.FullName, root));

    private static bool IsInLayer(IType type, string moduleRoot, string layer) =>
        Namespaces.IsWithin(type.Namespace.FullName, $"{moduleRoot}.{layer}");
}
