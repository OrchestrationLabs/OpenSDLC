namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>Folder names of the module layout in docs/ARCHITECTURE.md.</summary>
internal static class ModuleLayers
{
    public const string Contracts = "Contracts";

    public const string Domain = "Domain";

    public const string Application = "Application";

    public const string Infrastructure = "Infrastructure";

    /// <summary>
    /// Holds a module's ports. A port at its root belongs to the module's own infrastructure.
    /// A port in a folder below it is for an integration.
    /// </summary>
    public const string Ports = $"{Application}.Ports";

    /// <summary>What an integration may use of a module besides the ports meant for it.</summary>
    public static readonly IReadOnlyList<string> OpenToIntegrations = [Contracts, $"{Domain}.ValueObjects"];

    /// <summary>A module's registration class is named after the module with this ending.</summary>
    public const string RegistrationSuffix = "Module";
}
