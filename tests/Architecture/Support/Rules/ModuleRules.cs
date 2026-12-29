using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;
using ArchUnitNET.Loader;
using Assembly = System.Reflection.Assembly;

namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>
/// Finds the types that break the module rules of ADR 0014.
/// A module is every type under one root namespace. For a module assembly,
/// that root is the assembly name.
/// </summary>
internal sealed class ModuleRules(
    Architecture architecture, IReadOnlyCollection<string> moduleRoots, string integrationsRoot, string sharedRoot)
{
    public static ModuleRules Load(
        IEnumerable<Assembly> assemblies,
        IReadOnlyCollection<string> moduleRoots,
        string integrationsRoot,
        string sharedRoot) =>
        new(new ArchLoader().LoadAssemblies([.. assemblies]).Build(), moduleRoots, integrationsRoot, sharedRoot);

    /// <summary>A module may use another module only through its contracts.</summary>
    public IReadOnlyList<string> ReferencesPastContracts() => Describe(IsPastContracts);

    /// <summary>A module declares a port and never uses the integration that implements it.</summary>
    public IReadOnlyList<string> ReferencesToIntegrations() => Describe(IsReferenceToIntegration);

    /// <summary>An integration may use only the ports meant for it, and a module's value objects and contracts.</summary>
    public IReadOnlyList<string> IntegrationReferencesPastPorts() => Describe(IsIntegrationPastPorts);

    /// <summary>Only the contracts and the registration class of a module may be public.</summary>
    public IReadOnlyList<string> UnexpectedPublicTypes() => Names(IsUnexpectedPublic);

    /// <summary>Inside its own module, the contracts may use only the contracts.</summary>
    public IReadOnlyList<string> InnerReferencesInContracts() => Describe(IsInnerReferenceInContracts);

    /// <summary>The shared kernel may use only the base class library and itself.</summary>
    public IReadOnlyList<string> OuterReferencesInSharedKernel() => Describe(IsOuterReferenceInSharedKernel);

    /// <summary>
    /// Every type of a module, integration or shared assembly sits under the namespace named after the assembly.
    /// The other rules find them by namespace, so a type elsewhere would escape them.
    /// </summary>
    public IReadOnlyList<string> TypesOutsideAssemblyNamespace() => Names(IsOutsideAssemblyNamespace);

    /// <summary>A domain may use only the base class library, the shared kernel and module types.</summary>
    public IReadOnlyList<string> FrameworkReferencesInDomain() => Describe(IsFrameworkReferenceInDomain);

    /// <summary>Inside its own module, a domain may use only the domain and the contracts.</summary>
    public IReadOnlyList<string> OuterLayerReferencesInDomain() => Describe(IsOuterLayerReferenceInDomain);

    /// <summary>Inside its own module, the application layer may not use the infrastructure.</summary>
    public IReadOnlyList<string> InfrastructureReferencesInApplication() =>
        Describe(IsInfrastructureReferenceInApplication);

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

    private bool IsReferenceToIntegration(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is not null && IsIntegration(dependency.Target);

    private bool IsIntegrationPastPorts(ITypeDependency dependency) =>
        IsIntegration(dependency.Origin)
        && ModuleOf(dependency.Target) is { } module
        && !IsIntegrationPort(dependency.Target, module)
        && !ModuleLayers.OpenToIntegrations.Any(layer => IsInLayer(dependency.Target, module, layer));

    private bool IsUnexpectedPublic(IType type) =>
        type.Visibility == Visibility.Public
        && ModuleOf(type) is { } module
        && !IsInLayer(type, module, ModuleLayers.Contracts)
        && !IsRegistration(type, module);

    private bool IsInnerReferenceInContracts(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is { } module
        && IsInLayer(dependency.Origin, module, ModuleLayers.Contracts)
        && module.Equals(ModuleOf(dependency.Target), StringComparison.Ordinal)
        && !IsInLayer(dependency.Target, module, ModuleLayers.Contracts);

    private bool IsOutsideAssemblyNamespace(IType type) =>
        !type.IsCompilerGenerated
        && (moduleRoots.Contains(type.Assembly.Name, StringComparer.Ordinal)
            || Namespaces.IsWithin(type.Assembly.Name, integrationsRoot)
            || Namespaces.IsWithin(type.Assembly.Name, sharedRoot))
        && !Namespaces.IsWithin(type.Namespace.FullName, type.Assembly.Name);

    private bool IsOuterLayerReferenceInDomain(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is { } module
        && IsInLayer(dependency.Origin, module, ModuleLayers.Domain)
        && module.Equals(ModuleOf(dependency.Target), StringComparison.Ordinal)
        && !IsInLayer(dependency.Target, module, ModuleLayers.Domain)
        && !IsInLayer(dependency.Target, module, ModuleLayers.Contracts);

    private bool IsInfrastructureReferenceInApplication(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is { } module
        && IsInLayer(dependency.Origin, module, ModuleLayers.Application)
        && IsInLayer(dependency.Target, module, ModuleLayers.Infrastructure);

    private bool IsFrameworkReferenceInDomain(ITypeDependency dependency) =>
        ModuleOf(dependency.Origin) is { } origin
        && IsInLayer(dependency.Origin, origin, ModuleLayers.Domain)
        && ModuleOf(dependency.Target) is null
        && !IsShared(dependency.Target)
        && !IsBaseClassLibrary(dependency.Target);

    private bool IsOuterReferenceInSharedKernel(ITypeDependency dependency) =>
        IsShared(dependency.Origin) && !IsShared(dependency.Target) && !IsBaseClassLibrary(dependency.Target);

    private string? ModuleOf(IType type) =>
        moduleRoots.FirstOrDefault(root => Namespaces.IsWithin(type.Namespace.FullName, root));

    private bool IsIntegration(IType type) => Namespaces.IsWithin(type.Namespace.FullName, integrationsRoot);

    private bool IsShared(IType type) => Namespaces.IsWithin(type.Namespace.FullName, sharedRoot);

    private static bool IsBaseClassLibrary(IType type) =>
        Namespaces.IsWithin(type.Namespace.FullName, Namespaces.BaseClassLibrary);

    private static bool IsIntegrationPort(IType type, string moduleRoot) =>
        IsInLayer(type, moduleRoot, ModuleLayers.Ports)
        && !string.Equals(type.Namespace.FullName, $"{moduleRoot}.{ModuleLayers.Ports}", StringComparison.Ordinal);

    private static bool IsRegistration(IType type, string moduleRoot) =>
        string.Equals(type.Namespace.FullName, moduleRoot, StringComparison.Ordinal)
        && string.Equals(
            type.Name,
            moduleRoot[(moduleRoot.LastIndexOf('.') + 1)..] + ModuleLayers.RegistrationSuffix,
            StringComparison.Ordinal);

    private static bool IsInLayer(IType type, string moduleRoot, string layer) =>
        Namespaces.IsWithin(type.Namespace.FullName, $"{moduleRoot}.{layer}");
}
