using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows;
using System.Windows.Interop;

namespace TeleporteMoi;

public partial class App : Application
{
    private Mutex? inUse;
    private EventWaitHandle? reveal;
    private RegisteredWaitHandle? listener;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        bool simulation = e.Args.Contains("--simulation");
        bool login = e.Args is ["--connexion"];
        bool installed = string.Equals(Environment.ProcessPath, StartupSettings.Executable,
            StringComparison.OrdinalIgnoreCase);
        if (installed) inUse = new Mutex(false, @"Local\ugadavid.TeleporteMoi.InUse");
        var settings = new StartupSettings(installed && !simulation);
        if (login && !settings.LoginEnabled()) { Shutdown(); return; }

        if (!simulation)
        {
            using var identity = WindowsIdentity.GetCurrent();
            string channel = installed ? "Produit" : "Atelier";
            reveal = new EventWaitHandle(false, EventResetMode.AutoReset,
                $@"Local\ugadavid.TeleporteMoi.{identity.User}.{channel}", out bool first);
            if (!first)
            {
                if (!login)
                {
                    TransferActivation();
                    reveal.Set();
                }
                Shutdown();
                return;
            }
        }

        bool silent = settings.Background;
        var panel = new MainWindow(login ? [] : e.Args, null, settings: settings);
        MainWindow = panel;
        // Créer uniquement le destinataire des messages Windows. Aucune navigation
        // ni fenêtre visible tant que le premier rappel n'a pas capturé sa cible.
        new WindowInteropHelper(panel).EnsureHandle();
        if (reveal != null)
            listener = ThreadPool.RegisterWaitForSingleObject(reveal, (_,_) =>
                Dispatcher.InvokeAsync(() => panel.Reveal()), null, Timeout.Infinite, false);
        if (!silent || !panel.HasTray) panel.Reveal();
    }

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int processId);

    private static void TransferActivation()
    {
        using var current = Process.GetCurrentProcess();
        foreach (var other in Process.GetProcessesByName(current.ProcessName))
        {
            using (other)
            {
                try
                {
                    if (other.Id != current.Id && other.SessionId == current.SessionId &&
                        string.Equals(other.MainModule?.FileName, Environment.ProcessPath,
                            StringComparison.OrdinalIgnoreCase))
                        AllowSetForegroundWindow(other.Id);
                }
                catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
                {
                    // L'instance peut s'être arrêtée entre-temps.
                }
            }
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        listener?.Unregister(null);
        reveal?.Dispose();
        inUse?.Dispose();
        base.OnExit(e);
    }
}
