using Microsoft.Win32;
using System.IO;
using System.Runtime.InteropServices;
using static System.Environment;

namespace TeleporteMoi;

internal sealed record StartupView(bool Login, bool Background, string Notice);

internal sealed class StartupSettings(bool installed)
{
    internal static readonly string Executable = Path.Combine(GetFolderPath(SpecialFolder.LocalApplicationData),
        "Programs","TeleporteMoi","TeleporteMoi.exe");
    private const string Options = @"Software\ugadavid\TeleporteMoi";
    private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string Approval = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
    private const string Name = "TeleporteMoi";
    private static string Command => $"\"{Executable}\" --connexion";
    internal bool Installed => installed;
    private bool demoLogin, demoBackground;

    private static object? Read(string key, string name)
    {
        using var section = Registry.CurrentUser.OpenSubKey(key);
        return section?.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
    }

    private static bool Managed(object? value) =>
        string.Equals(value as string, Command, StringComparison.OrdinalIgnoreCase);

    internal static bool Disabled(object? value) => value is byte[] data && data.Length != 0 &&
        data[0] is not (0 or 2 or 6);

    internal bool Background
    {
        get
        {
            try { return installed && Read(Options,"Background") is 1; }
            catch { return false; } // En cas de doute, rester visible.
        }
    }

    internal bool LoginEnabled()
    {
        try
        {
            return installed && Managed(Read(Run,Name)) && !Disabled(Read(Approval,Name)) &&
                !HasManualShortcut();
        }
        catch { return false; }
    }

    private static bool HasManualShortcut()
    {
        foreach (var location in new[] { SpecialFolder.Startup, SpecialFolder.CommonStartup })
        {
            string folder = GetFolderPath(location);
            if (!Directory.Exists(folder)) continue;
            foreach (string file in Directory.EnumerateFiles(folder,"*.lnk"))
            {
                dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true)!)!;
                try
                {
                    dynamic link = shell.CreateShortcut(file);
                    try
                    {
                        if (string.Equals((string)link.TargetPath, Executable, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                    finally { Marshal.ReleaseComObject(link); }
                }
                finally { Marshal.ReleaseComObject(shell); }
            }
        }
        return false;
    }

    internal StartupView Update(string? choice = null, bool enabled = false)
    {
        if (!installed)
        {
            if (choice == "login") demoLogin = enabled;
            if (choice == "background") demoBackground = enabled;
            return new(demoLogin,demoBackground,"Essai temporaire · Seule la version installée règle le démarrage.");
        }
        bool login = false, background = Background;
        try
        {
            if (choice == "background")
            {
                using var settings = Registry.CurrentUser.CreateSubKey(Options);
                settings.SetValue("Background",enabled ? 1 : 0);
            }
            background = Read(Options,"Background") is 1;
            var entry = Read(Run,Name);
            login = Managed(entry);
            if (entry != null && !login)
                return new(false,background,"Entrée de démarrage différente · Vérifiez vos applications de démarrage dans Windows.");
            bool blocked = Disabled(Read(Approval,Name));
            bool manual = HasManualShortcut();
            if (choice == "login" && (!enabled || (!manual && !blocked)))
            {
                using var run = Registry.CurrentUser.CreateSubKey(Run);
                if (enabled) run.SetValue(Name,Command,RegistryValueKind.String);
                else if (Managed(run.GetValue(Name))) run.DeleteValue(Name,false);
                login = Managed(Read(Run,Name));
                if (login != enabled) throw new IOException();
                using var settings = Registry.CurrentUser.CreateSubKey(Options);
                settings.SetValue("Requested",enabled ? 1 : 0);
            }
            string notice = manual ? "Raccourci manuel détecté · Retirez-le du dossier Démarrage avant d’activer l’option." :
                blocked ? "Désactivé par Windows · Vérifiez Paramètres → Applications → Démarrage. Décochez pour retirer l’entrée." :
                !login && Read(Options,"Requested") is 1 ? "Entrée absente · Cochez de nouveau pour la rétablir." :
                choice != null ? "Préférences enregistrées" : "";
            return new(login,background,notice);
        }
        catch
        {
            return new(login,background,"Vérification ou enregistrement impossible · Rouvrez les préférences pour vérifier.");
        }
    }
}
