using System.Security.Cryptography;
using System.Text;

namespace OpenSDLC.Api.Sessions;

/// <summary>The secret of this installation, kept in a file. On Windows the folder decides who may read it.</summary>
internal sealed class OperatorSecret
{
    /// <summary>Hexadecimal digits, so 256 random bits.</summary>
    private const int Length = 64;

    private const UnixFileMode OwnerFolder = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;

    private const UnixFileMode OwnerFile = UnixFileMode.UserRead | UnixFileMode.UserWrite;

    private const UnixFileMode OtherUsers =
        UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute
        | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute;

    private readonly byte[] _value;

    private OperatorSecret(string value) => _value = Encoding.UTF8.GetBytes(value);

    /// <summary>Reads the secret, and generates it first when the file does not exist.</summary>
    public static OperatorSecret ReadOrCreate(string path)
    {
        if (!File.Exists(path))
        {
            Create(path);
        }

        return new OperatorSecret(Read(path));
    }

    /// <summary>Returns the text of the secret. Throws when it is incomplete or other users may open the file.</summary>
    public static string Read(string path)
    {
        RefuseOtherUsers(path);
        var value = File.ReadAllText(path).Trim();

        return value.Length >= Length
            ? value
            : throw new InvalidOperationException($"{path} holds no complete secret. Delete it and start again.");
    }

    /// <summary>Takes the same time wherever the first difference is.</summary>
    public bool Matches(string? given) =>
        given is not null && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given.Trim()), _value);

    private static void RefuseOtherUsers(string path)
    {
        if (!OperatingSystem.IsWindows() && (File.GetUnixFileMode(path) & OtherUsers) != UnixFileMode.None)
        {
            throw new InvalidOperationException($"Other users may open {path}. Allow only its owner, or delete it and start again.");
        }
    }

    private static void Create(string path)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write };

        if (OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(folder);
        }
        else
        {
            Directory.CreateDirectory(folder, OwnerFolder);
            options.UnixCreateMode = OwnerFile;
        }

        using var writer = new StreamWriter(path, options);
        writer.WriteLine(RandomNumberGenerator.GetHexString(Length, lowercase: true));
    }
}
