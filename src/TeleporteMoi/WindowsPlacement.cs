using System.Runtime.InteropServices;
using static TeleporteMoi.Native;

namespace TeleporteMoi;

internal sealed partial class WindowsDesktop
{
    [StructLayout(LayoutKind.Sequential)]
    private struct PlacementInfo
    {
        public int Length, Flags, Show, MinX, MinY, MaxX, MaxY;
        public Bounds Normal;
    }

    private const string User = "user32.dll";
    private const int RestoreToMaximized = 2;
    [DllImport(User)] private static extern bool GetWindowPlacement(nint hwnd, ref PlacementInfo info);
    [DllImport(User)] private static extern bool SetWindowPlacement(nint hwnd, ref PlacementInfo info);
    [DllImport(User)] private static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int w, int h, uint flags);
    [DllImport(User)] private static extern bool IsWindowEnabled(nint hwnd);
    [DllImport(User)] private static extern bool IsHungAppWindow(nint hwnd);
    [DllImport(User)] private static extern int GetSystemMetricsForDpi(int index, uint dpi);

    private static PlacementInfo PlacementOf(nint hwnd)
    {
        var info = new PlacementInfo { Length = Marshal.SizeOf<PlacementInfo>() };
        return GetWindowPlacement(hwnd,ref info) ? info : default;
    }

    private static RectPx Offset(RectPx r, int dx, int dy) => r with { X = r.X + dx, Y = r.Y + dy };
    private static RectPx Workspace(RectPx r, Display display, int sign) =>
        Offset(r, sign*(display.Work.X-display.Bounds.X), sign*(display.Work.Y-display.Bounds.Y));

    // Une fenêtre agrandie ne permet pas de mesurer directement ses marges normales.
    // Employer le cadre standard pour l'aperçu, garder la valeur Win32 exacte pour Z.
    private static RectPx StandardFrame(RectPx r, Display display, int sign)
    {
        uint dpi = (uint)Math.Round((display.Scale ?? 100)*0.96);
        int edge = Math.Max(0, GetSystemMetricsForDpi(32,dpi)+GetSystemMetricsForDpi(92,dpi)-1)*sign;
        return new(r.X+edge,r.Y,r.Width-2*edge,r.Height-edge);
    }

    private static AppWindow Measure(AppWindow w, Display[] displays)
    {
        var hwnd = w.Key.Handle;
        const uint thickFrame = 0x40000, disabled = 0x08000000;
        if ((GetWindowLongW(hwnd,-16) & (thickFrame | disabled)) != thickFrame || !IsWindowEnabled(hwnd))
            return w with { Locked = "Taille fixe ou fenêtre désactivée · Choisis une autre fenêtre" };
        var info = PlacementOf(hwnd);
        if (!info.Normal.Valid || IsHungAppWindow(hwnd))
            return w with { Locked = "Fenêtre indisponible · F5 ou A" };
        if (w.State == "Normale")
            return GetWindowRect(hwnd,out var rect) && rect.Valid ? w with { RestoreOuter=rect.Pixels }
                : w with { Locked="Cadre inaccessible · F5 ou A" };
        bool minimized = w.State == "Réduite";
        if (minimized && (info.Show != 2 || !IsIconic(hwnd) || (GetWindowLongW(hwnd,-16) & 0x20000) == 0))
            return w with { Locked = "Réduction non vérifiable · F5 ou A" };
        var monitor = minimized ? displays.FirstOrDefault(d => d.Handle == w.RestoreScreen)
            : Layout.Attached(displays,w.Frame!.Value);
        if (monitor is null) return w with { Locked = "Fenêtre hors écran" };
        var outer = Workspace(info.Normal.Pixels,monitor,1);
        var normal = StandardFrame(outer,monitor,1);
        if (normal.Width <= 0 || normal.Height <= 0)
            return w with { Locked = "Restauration incertaine · F5 ou A" };
        return w with { Normal = normal, RestoreOuter = outer,
            RestoreMaximized = minimized && (info.Flags & RestoreToMaximized) != 0 };
    }

    public Position? Apply(WindowKey key, Display[] displays, Position before, Position goal, Func<bool> active)
    {
        const uint noZOrder = 4, noActivate = 0x10, noOwnerZOrder = 0x200, asyncPosition = 0x4000;
        const int asyncPlacement = 4, maximize = 3, showWithoutActivation = 4, minimizeWithoutActivation = 7;
        var hwnd = key.Handle;
        var dest = Layout.Screen(displays,goal);
        if (dest is null || !active()) return null;
        var desktops = (IVirtualDesktopManager)new VirtualDesktopManager();
        try
        {
            Position? Observe()
            {
                if (!Valid(key)) return null;
                var w = Inspect(hwnd,desktops,displays);
                return w?.Key == key && Eligibility.Reason(w,displays) is null ? w.Position : null;
            }
            bool Ready(Position expected) => active() &&
                displays.SequenceEqual(Layout.Order(new(Monitors(),[]))) &&
                Observe() == expected && Valid(key) && active();

            Position? Settle(Position start)
            {
                Position? last = null;
                int stable = 0;
                for (int i = 0; i < 16; ++i)
                {
                    Thread.Sleep(25);
                    var next = Observe();
                    if (next is null) return null;
                    stable = next == last ? stable+1 : 0;
                    if (next != start && stable >= 3) return next;
                    last = next;
                }
                return last;
            }

            var current = before;
            if (before.Minimized != null || goal.Minimized != null || current.Maximized || goal.Maximized)
            {
                if (goal.Maximized && (GetWindowLongW(hwnd,-16) & 0x10000) == 0) return current;
                var info = PlacementOf(hwnd);
                if (!info.Normal.Valid) return null;
                var outer = goal.RestoreOuter ?? StandardFrame(goal.Normal,dest,-1);
                // Pour S sur place, conserver précisément les marges propres à cette application.
                if (goal.Maximized && before.Minimized == null && !before.Maximized && goal.Normal == before.Visible &&
                    GetWindowRect(hwnd,out var actual)) outer = actual.Pixels;
                var r = Workspace(outer,dest,-1);
                info.Normal = new Bounds { Left=r.X, Top=r.Y, Right=r.X+r.Width, Bottom=r.Y+r.Height };
                info.MaxX = info.MaxY = -1;
                info.Flags = asyncPlacement;
                // Ne pas demander directement SW_MAXIMIZE à une fenêtre réduite.
                // D'abord appliquer son rectangle de restauration sans activation.
                if (current.Minimized != null && goal.Maximized)
                {
                    info.Show = showWithoutActivation;
                    if (!Ready(current)) return null;
                    if (!SetWindowPlacement(hwnd,ref info)) return current;
                    var restored = Settle(current);
                    if (restored is null || restored.Minimized != null || restored.Maximized) return restored;
                    current = restored;
                }
                if (goal.Minimized?.RestoreMaximized == true) info.Flags |= RestoreToMaximized;
                info.Show = goal.Minimized != null ? minimizeWithoutActivation :
                    goal.Maximized ? maximize : showWithoutActivation;
                if (!Ready(current)) return current;
                if (!SetWindowPlacement(hwnd,ref info)) return current;
                var observed = Settle(current);
                if (goal.Minimized != null || goal.Maximized || observed is null || observed.Minimized != null ||
                    observed.Maximized || observed.Matches(goal,0) ||
                    (goal.RestoreOuter != null && observed.Matches(goal))) return observed;
                current = observed;
            }

            // SWP reçoit le cadre externe. Conserver les quatre écarts observés avec DWM.
            // Une seule reprise si le changement de DPI a modifié ces écarts.
            for (int pass = 0; pass < 2; ++pass)
            {
                if (!GetWindowRect(hwnd,out var rect) || !rect.Valid) return current;
                var outer = rect.Pixels;
                var visible = current.Visible;
                var wanted = goal.Visible;
                if (!Ready(current)) return current;
                if (!SetWindowPos(hwnd,0,wanted.X+outer.X-visible.X,wanted.Y+outer.Y-visible.Y,
                    wanted.Width+outer.Width-visible.Width,wanted.Height+outer.Height-visible.Height,
                    noZOrder | noActivate | noOwnerZOrder | asyncPosition)) return current;
                var next = Settle(current);
                if (next is null || next.Minimized != null || next.Maximized || next.Matches(goal,0) || next == current ||
                    Layout.Attached(displays,visible)?.Scale == dest.Scale) return next;
                current = next;
            }
            return current;
        }
        finally { Marshal.ReleaseComObject(desktops); }
    }
}
