using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>A throwaway certificate authority and the certificate of the mock provider.</summary>
internal static class TrialCertificate
{
    private const string ServerAuthentication = "1.3.6.1.5.5.7.3.1";

    /// <summary>Creates both. The gateway must trust the first, the mock provider presents the second.</summary>
    public static (string Authority, X509Certificate2 Server) Create(string hostName)
    {
        var (start, end) = (DateTimeOffset.UtcNow.AddHours(-1), DateTimeOffset.UtcNow.AddDays(1));
        using var authorityKey = RSA.Create(2048);
        var authorityRequest = Request("CN=OpenSDLC trial authority", authorityKey);
        authorityRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
        using var authority = authorityRequest.CreateSelfSigned(start, end);

        using var serverKey = RSA.Create(2048);
        var serverRequest = Request($"CN={hostName}", serverKey);
        serverRequest.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension([new Oid(ServerAuthentication)], false));
        var names = new SubjectAlternativeNameBuilder();
        names.AddDnsName(hostName);
        serverRequest.CertificateExtensions.Add(names.Build());
        using var server = serverRequest.Create(authority, start.AddMinutes(1), end.AddMinutes(-1), RandomNumberGenerator.GetBytes(8));
        return (authority.ExportCertificatePem(), server.CopyWithPrivateKey(serverKey));
    }

    private static CertificateRequest Request(string name, RSA key) =>
        new(name, key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
}
