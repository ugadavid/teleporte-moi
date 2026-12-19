using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace TeleporteMoi;

internal sealed record Appearance(string Theme = "auto", int Amount = 0)
{
    internal const int Maximum = 34;
    internal static bool Known(string? value) => value is "auto" or "light" or "dark";

    internal static Appearance Load(string path)
    {
        try
        {
            if (new FileInfo(path) is { Exists:true, Length: <= 256 } &&
                JsonSerializer.Deserialize<Appearance>(File.ReadAllText(path),JsonSerializerOptions.Web) is { } value &&
                Known(value.Theme) && value.Amount is >= 0 and <= Maximum) return value;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
        return new();
    }

    internal bool Save(string path)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path,JsonSerializer.Serialize(this,JsonSerializerOptions.Web));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    internal static object BuildInfo(string runtime, bool simulation)
    {
        var assembly = typeof(App).Assembly;
        var meta = assembly.GetCustomAttributes<AssemblyMetadataAttribute>().ToDictionary(a=>a.Key,a=>a.Value);
        var parts = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+');
        return new {
            name = assembly.GetCustomAttribute<AssemblyProductAttribute>()!.Product,
            version = parts[0], edition = meta["Edition"],
            revision = parts.Length > 1 && parts[1].Length >= 7 ? parts[1][..7] : null,
            date = DateOnly.ParseExact(meta["Date"]!,"yyyy-MM-dd",CultureInfo.InvariantCulture)
                .ToString("d MMMM yyyy",CultureInfo.GetCultureInfo("fr-FR")),
            simulation, dotnet = Environment.Version.ToString(),
            wpf = typeof(System.Windows.Window).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion.Split('+')[0],
            sdk = meta["WebViewSdk"], runtime, maximum = Maximum
        };
    }
}
