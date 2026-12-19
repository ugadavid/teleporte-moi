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

    // Partager le corps de la V2 et le bandeau V3. Ne jamais charger le scénario
    // ni les données de simulation en mode réel.
    internal static string Compose(byte[] template, bool simulation = false)
    {
        if (Convert.ToHexString(SHA256.HashData(template)) != Reference)
            throw new InvalidDataException("La maquette V2 n’est pas celle validée. Recompilez l’atelier.");

        string source = Encoding.UTF8.GetString(template);
        int At(string marker) => source.IndexOf(marker, StringComparison.Ordinal);
        string html = simulation ? source : source[..At("const loc=")]
            .Replace("Maquette V2", "Bureau réel")
            .Replace("Simulation sur trois écrans", "Bureau réel avec déplacements")
            .Replace("Captures d’écran", "Lecture du bureau…")
            .Replace("Les trois écrans de Zenith Ice", "Écrans numérotés par l’atelier")
            .Replace("Écran de destination", "Écrans · numéros de l’atelier")
            .Replace("<span class=\"rescue\">1</span>", "")
            .Replace("</style>\n<section", "</style>\n<style>" + Resource("Bureau.css") + "</style>\n<section")
            + source[At("const groups=")..At("const pos=")]
            + source[At("const css=")..At("const appIcon=")]
            + Resource("Bureau.js") + "\n})();\n</script></div></body></html>";
        var top = html.IndexOf("<div class=\"row top\">",StringComparison.Ordinal);
        var body = html.IndexOf("<div class=\"body\">",StringComparison.Ordinal);
        using var fox = typeof(DesktopPage).Assembly.GetManifestResourceStream("TeleporteMoi.Renard.png")!;
        var image = new byte[fox.Length];
        fox.ReadExactly(image);
        var header = Resource("Palette.html").Replace("{{mode}}",simulation ? "Simulation · V3" : "Bureau réel")
            .Replace("{{fox}}",Convert.ToBase64String(image));
        html = html[..top] + header + html[body..];
        return html.Replace("class=\"viz-dotted-background\"","")
            .Replace("Maquette V2","Simulation")
            .Replace("<div class=\"bar\">","</div></div><div class=\"bar\">")
            .Replace("</head>","<script>document.documentElement.style.colorScheme=/*SCHEME*/</script></head>")
            .Replace("<section class=\"palette\"", "<style>"+Resource("Palette.css")+"</style><section class=\"palette\"")
            .Replace("</body>", "<script>\n" + Resource("Palette.js") + "\n</script></body>");
    }

    internal static void Install(CoreWebView2 web, string path, bool simulation, Func<Appearance> preferences)
    {
        var template = Compose(File.ReadAllBytes(path),simulation);
        var info = Appearance.BuildInfo(web.Environment.BrowserVersionString,simulation);
        MemoryStream Document()
        {
            var preference = preferences();
            var settings = System.Text.Json.JsonSerializer.Serialize(new {
                theme = preference.Theme, amount = preference.Amount, info
            });
            string scheme = preference.Theme == "auto" ? "light dark" : preference.Theme;
            string page = template.Replace("/*SCHEME*/","'"+scheme+"'").Replace("/*SETTINGS*/",settings);
            return new MemoryStream(Encoding.UTF8.GetBytes(page), false);
        }
        const string headers = "Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\n" +
            "Content-Security-Policy: default-src 'none'; img-src data:; script-src 'unsafe-inline'; " +
            "style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'\r\n" +
            "Permissions-Policy: fullscreen=()";
        web.Settings.AreHostObjectsAllowed = false;
        web.Settings.AreDevToolsEnabled = false;
        web.Settings.IsBuiltInErrorPageEnabled = false;
        web.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All,
            CoreWebView2WebResourceRequestSourceKinds.All);
        web.WebResourceRequested += (_, args) =>
        {
            args.Response = args.Request.Uri == Address && args.ResourceContext == CoreWebView2WebResourceContext.Document
                ? web.Environment.CreateWebResourceResponse(Document(), 200, "OK", headers)
                : web.Environment.CreateWebResourceResponse(null, 403, "Forbidden", "");
        };
    }
}
