using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Web.WebView2.Core;

namespace TeleporteMoi;

internal static class DesktopPage
{
    internal const string Address = "https://atelier.invalid/";
    private const string Reference = "5434A00D846AC82A71193B4DCB7942C91EF67AAFD952779EE0833347AEFEE9DA";

    private static string Resource(string name)
    {
        using var stream = typeof(DesktopPage).Assembly.GetManifestResourceStream("TeleporteMoi." + name);
        using var reader = new StreamReader(stream!);
        return reader.ReadToEnd();
    }

    // Conserver l'enveloppe, les icônes, le style, les composants et les familles de la
    // référence figée. Ne jamais charger son scénario ni ses données en mode réel.
    internal static byte[] Compose(byte[] template)
    {
        if (Convert.ToHexString(SHA256.HashData(template)) != Reference)
            throw new InvalidDataException("La maquette V2 n’est pas celle validée. Recompilez l’atelier.");

        string source = Encoding.UTF8.GetString(template);
        int At(string marker) => source.IndexOf(marker, StringComparison.Ordinal);
        string html = source[..At("const loc=")]
            .Replace("Maquette V2", "Bureau réel")
            .Replace("Simulation sur trois écrans", "Bureau réel en lecture seule")
            .Replace("Simulation · V2", "Bureau réel · Lecture seule")
            .Replace("Captures d’écran", "Lecture du bureau…")
            .Replace("Les trois écrans de Zenith Ice", "Écrans numérotés par l’atelier")
            .Replace("Écran de destination", "Écrans · numéros de l’atelier")
            .Replace("<span class=\"rescue\">1</span>", "")
            .Replace("</style>\n<section", "</style>\n<style>" + Resource("Bureau.css") + "</style>\n<section")
            + source[At("const groups=")..At("const pos=")]
            + source[At("const css=")..At("const appIcon=")]
            + Resource("Bureau.js") + "\n})();\n</script></div></body></html>";
        return Encoding.UTF8.GetBytes(html);
    }

    internal static void Install(CoreWebView2 web, string path)
    {
        var page = Compose(File.ReadAllBytes(path));
        const string headers = "Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\n" +
            "Content-Security-Policy: default-src 'none'; script-src 'unsafe-inline'; " +
            "style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'";
        web.Settings.AreHostObjectsAllowed = false;
        web.Settings.AreDevToolsEnabled = false;
        web.Settings.IsBuiltInErrorPageEnabled = false;
        web.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All,
            CoreWebView2WebResourceRequestSourceKinds.All);
        web.WebResourceRequested += (_, args) =>
        {
            args.Response = args.Request.Uri == Address && args.ResourceContext == CoreWebView2WebResourceContext.Document
                ? web.Environment.CreateWebResourceResponse(new MemoryStream(page, false), 200, "OK", headers)
                : web.Environment.CreateWebResourceResponse(null, 403, "Forbidden", "");
        };
    }
}
