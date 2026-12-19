namespace TeleporteMoi;

// Rectangles en pixels physiques du bureau virtuel. Bords droit et bas exclus.
internal readonly record struct RectPx(int X, int Y, int Width, int Height)
{
    internal long Area => (long)Width * Height;

    internal RectPx Intersect(RectPx other)
    {
        int x = Math.Max(X, other.X), y = Math.Max(Y, other.Y);
        return new(x, y, Math.Max(0, Math.Min(X + Width, other.X + other.Width) - x),
            Math.Max(0, Math.Min(Y + Height, other.Y + other.Height) - y));
    }

    internal RectPx RelativeTo(RectPx parent) => this with { X = X - parent.X, Y = Y - parent.Y };
}

internal readonly record struct WindowKey(nint Handle, uint Process, uint Thread, long Started, string Class);
internal record Display(nint Handle, RectPx Bounds, RectPx Work, bool Primary, int? Scale);
internal record AppWindow(WindowKey Key, string App, string Title, string State, RectPx? Frame,
    nint RestoreScreen = 0, RectPx? Normal = null, RectPx? RestoreOuter = null, string? Locked = null,
    bool RestoreMaximized = false)
{
    internal Position? Position => State == "Réduite"
        ? Normal is { } normal && RestoreScreen != 0 && RestoreOuter is { } outer
            ? new(default,normal,false,outer,new(RestoreScreen,RestoreMaximized)) : null
        : Frame is { } frame
        ? new(frame, Normal ?? frame, State == "Agrandie", RestoreOuter) : null;
}
internal record Inventory(List<Display> Displays, List<AppWindow> Windows, bool Incomplete = false);

internal interface IDesktop
{
    WindowKey? CaptureForeground();
    Inventory Read(CancellationToken token);
    bool Valid(WindowKey key);
    bool PanelInFront(nint panel);
    Position? Apply(WindowKey key, Display[] displays, Position before, Position goal, Func<bool> active);
}

// Seuls ces objets, dépourvus de références Win32, peuvent partir vers la page.
internal record ScreenView(int Number, RectPx Bounds, RectPx Work, bool Primary, int? Scale, string Orientation);
internal record Part(int Screen, RectPx Box);
internal record WindowView(int Id, string App, string Title, string State, int? Screen, Part[] Parts);
internal record DesktopView(ScreenView[] Screens, WindowView[] Windows, int? Target, bool Incomplete,
    Controls Controls);

internal sealed class DesktopSession(IDesktop desktop)
{
    private Dictionary<int, WindowKey> keys = [];
    private int nextId;
    private Inventory current = new([], []);
    private readonly PlacementHistory history = new();
    private int? targetId;
    internal string? Notice { get; private set; }
    internal int Revision { get; private set; }
    internal WindowKey? Origin { get; private set; }
    internal WindowKey? Target { get; private set; }
    internal bool Loading { get; private set; }

    internal int Begin(bool recall, WindowKey? origin)
    {
        if (recall) Origin = Target = origin;
        Loading = true;
        return ++Revision;
    }

    internal DesktopView? Complete(int revision, Inventory data)
    {
        if (revision != Revision) return null;
        var displays = Layout.Order(data);
        Notice = history.Check(data, Target);
        if (current.Displays.Count > 0 && !displays.SequenceEqual(Layout.Order(current)))
            Notice = "Écrans modifiés · Vérifie la destination";
        current = data;
        var screens = displays.Select((d, i) => new ScreenView(i + 1, d.Bounds,
            d.Work.Intersect(d.Bounds).RelativeTo(d.Bounds), d.Primary, d.Scale,
            d.Bounds.Width < d.Bounds.Height ? "Portrait" : "Paysage")).ToArray();

        var previous = keys.ToDictionary(k => k.Value, k => k.Key);
        keys = [];
        var windows = new List<WindowView>();
        int? target = null;
        foreach (var group in data.Windows.GroupBy(w => w.Key.Handle))
        {
            // Un même HWND vu avec deux identités pendant le relevé est ambigu.
            var w = group.First();
            if (group.Any(item => item.Key != w.Key)) continue;
            if (!previous.TryGetValue(w.Key, out int id)) id = ++nextId;
            keys.Add(id, w.Key);
            var parts = new List<Part>();
            int? screen = null;
            long largest = 0;
            for (int i = 0; i < displays.Length; ++i)
            {
                if (w.State == "Réduite")
                {
                    if (displays[i].Handle == w.RestoreScreen) screen = i + 1;
                    continue;
                }
                if (w.Frame is not { } frame) continue;
                var area = frame.Intersect(displays[i].Bounds);
                if (area.Area == 0) continue;
                parts.Add(new(i + 1, area.RelativeTo(displays[i].Bounds)));
                // En cas d'égalité, garder le premier écran dans l'ordre de l'atelier.
                if (area.Area > largest)
                {
                    screen = i + 1;
                    largest = area.Area;
                }
            }

            var state = screen is null && w.State != "Réduite" ? "Hors écran" : w.State;
            windows.Add(new(id, w.App, string.IsNullOrWhiteSpace(w.Title) ? "Sans titre" : w.Title,
                state, screen, parts.ToArray()));
            if (Target == w.Key && desktop.Valid(w.Key)) target = id;
        }
        if (target is null) Target = null;
        Loading = false;
        targetId = target;
        return new(screens, windows.ToArray(), target, data.Incomplete, history.Panel(data, Target));
    }

    internal bool Select(int revision, int id)
    {
        if (Loading || revision != Revision || !keys.TryGetValue(id, out var key) || !desktop.Valid(key))
            return false;
        Target = key;
        return true;
    }

    internal DesktopView Redraw() => Complete(Begin(false, null), current)!;

    internal MoveRequest? Prepare(int revision, int id, string mode, int screen)
    {
        if (Loading || revision != Revision || id != targetId || Target is not { } key ||
            !Layout.Known(mode) || screen < 1 || screen > current.Displays.Count) return null;
        return history.Plan(current, key, mode, screen);
    }

    internal DesktopView? Finish(int revision, MoveResult result)
    {
        if (revision != Revision) return null;
        history.Record(result);
        return Complete(revision, result.Data);
    }
}
