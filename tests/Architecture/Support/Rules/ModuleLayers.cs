namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>Folder names of the module layout in docs/ARCHITECTURE.md.</summary>
internal static class ModuleLayers
{
    public const string Contracts = "Contracts";

    public const string Domain = "Domain";

    public const string Application = "Application";

    public const string Infrastructure = "Infrastructure";

    /// <summary>What an integration may use of the module whose port it implements.</summary>
    public static readonly IReadOnlyList<string> OpenToIntegrations =
        [Contracts, $"{Application}.Ports", $"{Domain}.ValueObjects"];

    /// <summary>A module's registration class is named after the module with this ending.</summary>
    public const string RegistrationSuffix = "Module";
}
