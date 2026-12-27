using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;
using ArchUnitNET.Loader;
using Assembly = System.Reflection.Assembly;

namespace OpenSDLC.ArchitectureTests.Support;

/// <summary>
/// Finds the types that break the module rules of ADR 0014.
/// A module is every type under one root namespace. For a module assembly,
/// that root is the assembly name.
/// </summary>
internal sealed class ModuleRules(Architecture architecture, IReadOnlyCollection<string> moduleRoots)
{
    public static ModuleRules Load(IEnumerable<Assembly> assemblies, IReadOnlyCollection<string> moduleRoots) =>
        new(new ArchLoader().LoadAssemblies([.. assemblies]).Build(), moduleRoots);

    /// <summary>A module may use another module only through its contracts.</summary>
    public IReadOnlyList<string> ReferencesPastContracts() => Describe(IsPastContracts);

    /// <summary>Only the contracts of a module may be public.</summary>
    public IReadOnlyList<string> PublicTypesOutsideContracts() => Names(IsPublicOutsideContracts);

    /// <summary>
    /// Every type of a module assembly sits under the namespace named after the assembly.
    /// The other rules find a module by namespace, so a type elsewhere would escape them.
    /// </summary>
    public IReadOnlyList<string> TypesOutsideModuleNamespace() => Names(IsOutsideModuleNamespace);

    /// <summary>A domain may use only the base class library and module types.</summary>
    public IReadOnlyList<string> FrameworkReferencesInDomain() => Describe(IsFrameworkReferenceInDomain);

    /// <summary>Inside its own module, a domain may use only the domain and the contracts.</summary>
    public IReadOnlyList<string> OuterLayerReferencesInDomain() => Describe(IsOuterLayerReferenceInDomain);

    private IReadOnlyList<string> Names(Func<IType, bool> breaksRule) =>
        [.. architecture.Types.Where(breaksRule).Select(type => type.FullName).Order(StringComparer.Ordinal)];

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

    private bool IsPublicOutsideContracts(IType type) =>
        type.Visibility == Visibility.Public
        && ModuleOf(type) is { } module
        && !IsInLayer(type, module, ModuleLayers.Contracts);

    private bool IsOutsideModuleNamespace(IType type) =>
        !type.IsCompilerGenerated
        && moduleRoots.Contains(type.Assembly.Name, StringComparer.Ordinal)
        && !Namespaces.IsWithin(type.Namespace.FullName, type.Assembly.Name);

    private bool IsOuterLayerReferenceInDomain(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is { } module
        && IsInLayer(dependency.Origin, module, ModuleLayers.Domain)
        && module.Equals(ModuleOf(dependency.Target), StringComparison.Ordinal)
        && !IsInLayer(dependency.Target, module, ModuleLayers.Domain)
        && !IsInLayer(dependency.Target, module, ModuleLayers.Contracts);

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
