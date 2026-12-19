using System.Runtime.InteropServices;
using System.Text;
using static TeleporteMoi.Native;

namespace TeleporteMoi;

internal sealed partial class WindowsDesktop : IDesktop
{
    // Appelé dans WM_HOTKEY, avant tout changement d'activation. Aucun titre lu ici.
    public WindowKey? CaptureForeground() => Identify(GetForegroundWindow());
    public bool PanelInFront(nint panel) => panel != 0 && GetForegroundWindow() == panel;

    private static WindowKey? Identify(nint hwnd)
    {
        if (hwnd == 0) return null;
        var thread = GetWindowThreadProcessId(hwnd, out var pid);
        if (thread == 0 || pid == 0 || pid == Environment.ProcessId) return null;
        var name = new StringBuilder(256);
        if (GetClassNameW(hwnd, name, name.Capacity) == 0) return null;
        using var process = OpenProcess(QueryLimitedInformation, false, pid);
        if (process.IsInvalid || !GetProcessTimes(process, out long started, out _, out _, out _)) return null;
        if (GetWindowThreadProcessId(hwnd, out var check) != thread || check != pid) return null;
        return new(hwnd, pid, thread, started, name.ToString());
    }

    public bool Valid(WindowKey key) => IsWindowVisible(key.Handle) && Identify(key.Handle) == key &&
        ReadCloaked(key.Handle, 14, out var cloaked, sizeof(int)) == 0 && cloaked == 0;

    internal static bool Relevant(string name, uint style, uint extended, bool owned)
    {
        const uint child = 0x40000000, tool = 0x80, noActivate = 0x08000000, appWindow = 0x40000;
        if ((style & child) != 0 || (extended & (tool | noActivate)) != 0) return false;
        if (owned && (extended & appWindow) == 0 && name != "#32770") return false;
        return name is not ("Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd"
            or "Windows.UI.Core.CoreWindow" or "ApplicationManager_DesktopShellWindow"
            or "XamlExplorerHostIslandWindow" or "tooltips_class32" or "SysShadow" or "#32768");
    }

    private static string ApplicationName(uint processId)
    {
        // Ne conserver que le nom de l'exécutable.
        using var process = OpenProcess(QueryLimitedInformation, false, processId);
        var text = new StringBuilder(1024);
        int size = text.Capacity;
        if (process.IsInvalid || !QueryFullProcessImageNameW(process, 0, text, ref size)) return "Application";
        return System.IO.Path.GetFileNameWithoutExtension(text.ToString()) switch
        {
            "explorer" => "Explorateur",
            "Notepad" or "notepad" => "Bloc-notes",
            "msedge" => "Edge",
            "chrome" => "Chrome",
            "firefox" => "Firefox",
            "ApplicationFrameHost" => "Application Windows",
            var name => name
        };
    }

    private AppWindow? Inspect(nint hwnd, IVirtualDesktopManager desktops, Display[] displays)
    {
        if (!IsWindowVisible(hwnd) || Identify(hwnd) is not { } key) return null;
        if (!Relevant(key.Class, GetWindowLongW(hwnd, -16), GetWindowLongW(hwnd, -20),
            GetWindow(hwnd, 4) != 0)) return null;
        if (ReadCloaked(hwnd, 14, out var cloaked, sizeof(int)) != 0 || cloaked != 0) return null;
        if (desktops.IsWindowOnCurrentVirtualDesktop(hwnd, out var current) != 0 || !current) return null;

        var app = ApplicationName(key.Process);
        if (app is "TeleporteMoi" or "msedgewebview2" or "ShellExperienceHost" or "StartMenuExperienceHost"
            or "SearchHost" or "TextInputHost" or "LockApp") return null;
        var title = new StringBuilder(512);
        GetWindowTextW(hwnd, title, title.Capacity);
        if (title.Length == 0 && (GetWindowLongW(hwnd, -16) & 0x00C00000) == 0) return null;

        bool minimized = IsIconic(hwnd);
        RectPx? frame = null;
        if (!minimized)
        {
            // DWMWA_EXTENDED_FRAME_BOUNDS exclut la bordure invisible de redimensionnement.
            if (ReadFrame(hwnd, 9, out var box, Marshal.SizeOf<Bounds>()) != 0 || !box.Valid)
                if (!GetWindowRect(hwnd, out box) || !box.Valid) return null;
            frame = box.Pixels;
        }
        var state = minimized ? "Réduite" : IsZoomed(hwnd) ? "Agrandie" : "Normale";
        var restore = minimized ? MonitorFromWindow(hwnd, 2) : 0;
        if (!Valid(key)) return null;
        var window = new AppWindow(key, app, title.ToString().Trim(), state, frame, restore);
        return minimized ? window : Measure(window,displays);
    }

    private static List<Display> Monitors()
    {
        var monitors = new List<Display>();
        var active = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var device = new DisplayDevice { Size = Marshal.SizeOf<DisplayDevice>() };
        for (uint i = 0; EnumDisplayDevicesW(null, i, ref device, 0); i++)
        {
            // DISPLAY_DEVICE_ATTACHED_TO_DESKTOP sans DISPLAY_DEVICE_MIRRORING_DRIVER.
            if ((device.Flags & 0x9) == 1) active.Add(device.Name);
        }
        if (!EnumDisplayMonitors(0, 0, (monitor, _, _, _) =>
        {
            var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
            if (!GetMonitorInfoW(monitor, ref info) || !info.Full.Valid || !active.Contains(info.Name))
                return true;
            int? scale = GetDpiForMonitor(monitor, 0, out uint dpi, out _) == 0
                ? (int)Math.Round(dpi * 100.0 / 96) : null;
            monitors.Add(new(monitor, info.Full.Pixels, info.Work.Pixels, (info.Flags & 1) != 0, scale));
            return true;
        }, 0)) return [];
        return monitors;
    }

    public Inventory Read(CancellationToken token)
    {
        var monitors = Monitors();
        if (monitors.Count == 0) return new([], [], true);
        var sorted = Layout.Order(new(monitors,[]));
        var windows = new List<AppWindow>();
        bool incomplete = false;

        // Le gestionnaire COM reste sur ce seul thread de travail. En cas d'échec,
        // n'afficher aucune fenêtre dont le bureau virtuel n'est pas vérifiable.
        IVirtualDesktopManager? desktops = null;
        try
        {
            desktops = (IVirtualDesktopManager)new VirtualDesktopManager();
            var shell = GetShellWindow();
            if (!EnumWindows((hwnd, _) =>
            {
                if (token.IsCancellationRequested) return false;
                if (hwnd == shell) return true;
                try
                {
                    if (Inspect(hwnd, desktops, sorted) is { } window) windows.Add(window);
                }
                catch (Exception ex) when (ex is COMException or ArgumentException or InvalidOperationException)
                {
                    incomplete = true;
                }
                return true;
            }, 0)) incomplete = true;
            token.ThrowIfCancellationRequested();
            return new(monitors, windows, incomplete);
        }
        catch (COMException)
        {
            return new(monitors, [], true);
        }
        finally
        {
            if (desktops is not null) Marshal.ReleaseComObject(desktops);
        }
    }
}
