namespace OpenSDLC.AppHost;

/// <summary>Names and paths the local stack is started with.</summary>
internal static class ResourceNames
{
    public const string Postgres = "postgres";

    /// <summary>Also the name of the API's connection string.</summary>
    public const string Database = "opensdlc";

    public const string Api = "api";

    public const string ApiProject = "../OpenSDLC.Api/OpenSDLC.Api.csproj";

    public const string ApiHealthPath = "/health";

    public const string Web = "web";

    public const string WebFolder = "../../frontend";

    /// <summary>The variable the UI dev server reads its proxy target from.</summary>
    public const string WebApiTarget = "API_PROXY_TARGET";

    public const string HttpEndpoint = "http";

    /// <summary>The port the UI is opened on. Vite's own default.</summary>
    public const int WebPort = 5173;
}
