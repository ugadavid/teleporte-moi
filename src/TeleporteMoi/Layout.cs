namespace TeleporteMoi;

internal sealed record MinimizedState(nint Screen, bool RestoreMaximized);

// Une fenêtre réduite n'a pas de cadre visible. Son rectangle normal et l'état
// de son prochain rétablissement sont indépendants des coordonnées de l'icône.
internal sealed record Position(RectPx Visible, RectPx Normal, bool Maximized = false,
    RectPx? RestoreOuter = null, MinimizedState? Minimized = null)
{
    internal static Position Regular(RectPx frame) => new(frame, frame);

    internal static bool Near(RectPx a, RectPx b, int tolerance = 2) =>
        Math.Abs(a.X - b.X) <= tolerance && Math.Abs(a.Y - b.Y) <= tolerance &&
        Math.Abs(a.X + a.Width - b.X - b.Width) <= tolerance &&
        Math.Abs(a.Y + a.Height - b.Y - b.Height) <= tolerance;

    internal bool Matches(Position expected, int tolerance = 2)
    {
        if (Minimized != null || expected.Minimized != null) return this == expected;
        if (Maximized != expected.Maximized) return false;
        if (expected.RestoreOuter is { } outer && RestoreOuter != outer) return false;
        return Near(Visible,expected.Visible,tolerance) && (!Maximized || Near(Normal,expected.Normal,tolerance));
    }
}

internal static class Layout
{
    internal static readonly string[] Modes =
        ["bq","bs","bd","bf","bc","wq","ws","wd","wf","tq","ts","td","tf","tg","space"];
    internal static bool Known(string mode) => mode == "z" || Modes.Contains(mode);

    internal static Display[] Order(Inventory data) => data.Displays.OrderBy(d => d.Bounds.X)
        .ThenBy(d => d.Bounds.Y).ThenByDescending(d => d.Primary).ToArray();

    internal static Display? Attached(Display[] displays, RectPx box) => displays
        .Where(d => box.Intersect(d.Bounds).Area > 0).MaxBy(d => box.Intersect(d.Bounds).Area);

    internal static Display? Screen(Display[] displays, Position pose) => pose.Minimized is { } m
        ? displays.FirstOrDefault(d => d.Handle == m.Screen) : Attached(displays,pose.Visible);

    internal static bool Accessible(Display[] displays, Position pose) => pose.Minimized != null
        ? pose.RestoreOuter is { Area: > 0 } && Screen(displays,pose) is { } screen &&
          screen.Work.Intersect(pose.Normal).Area > 0
        : displays.Any(d => d.Work.Intersect(pose.Visible).Area > 0) &&
          displays.Any(d => d.Work.Intersect(pose.Normal).Area > 0);

    // Les deux côtés d'une séparation partagent exactement le même arrondi.
    private static int Scale(int value, int size, int newSize) =>
        (int)Math.Round((double)value * newSize / size, MidpointRounding.AwayFromZero);

    private static RectPx Across(RectPx rect, Display source, Display dest)
    {
        if (source == dest) return rect;
        var a = source.Work;
        var b = dest.Work;
        int X(int x) => b.X + Scale(x - a.X, a.Width, b.Width);
        int Y(int y) => b.Y + Scale(y - a.Y, a.Height, b.Height);
        int left = X(rect.X), top = Y(rect.Y);
        return new(left, top, X(rect.X + rect.Width) - left, Y(rect.Y + rect.Height) - top);
    }

    internal static Position Compute(string mode, Position now, Display source,
        Display dest, RectPx reference, Display original)
    {
        if (now.Minimized is { } m)
            now = new(m.RestoreMaximized ? source.Work : now.Normal, now.Normal,
                m.RestoreMaximized, now.RestoreOuter);
        var work = dest.Work;
        Position Tile(int start, int end, int count, int row = 0, int rows = 1)
        {
            int x = Scale(start,count,work.Width), y = Scale(row,rows,work.Height);
            return Position.Regular(new(work.X+x, work.Y+y, Scale(end,count,work.Width)-x,
                Scale(row+1,rows,work.Height)-y));
        }
        var normal = Across(now.Normal, source, dest);
        int w = Math.Min(now.Normal.Width, work.Width), h = Math.Min(now.Normal.Height, work.Height);
        return mode switch
        {
            "bq" => Tile(0,1,2), "bd" => Tile(1,2,2),
            "bs" when now.Maximized && source == dest => now,
            "bs" => new(work,normal,true,source == dest ? now.RestoreOuter : null),
            "bf" => Position.Regular(Across(reference,original,dest)),
            "bc" => Position.Regular(new(work.X+(work.Width-w)/2,work.Y+(work.Height-h)/2,w,h)),
            "wq" => Tile(0,1,2,0,2), "ws" => Tile(1,2,2,0,2),
            "wd" => Tile(0,1,2,1,2), "wf" => Tile(1,2,2,1,2),
            "tq" => Tile(0,1,3), "ts" => Tile(1,2,3), "td" => Tile(2,3,3),
            "tf" => Tile(0,2,3), "tg" => Tile(1,3,3),
            "space" when source == dest => now,
            "space" when now.Maximized => new(work,normal,true),
            "space" => Position.Regular(Across(now.Visible,source,dest)),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }

    internal static Part[] Project(RectPx box, Display[] displays) => displays
        .Select((s,i) => new Part(i+1, box.Intersect(s.Bounds).RelativeTo(s.Bounds)))
        .Where(p => p.Box.Area > 0).ToArray();
}
