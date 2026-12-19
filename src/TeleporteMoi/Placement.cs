namespace TeleporteMoi;

internal record Controls(bool Undo, string? Reason, Dictionary<string, Part[]> Previews);
internal record MoveRequest(WindowKey Key, Display[] Displays, Position Before, Position Goal, bool Undo);
internal record MoveResult(MoveRequest Request, Inventory Data, bool Success, string Message, Position? Changed = null);

internal static class Eligibility
{
    internal static AppWindow? Find(Inventory data, WindowKey key)
    {
        var entries = data.Windows.Where(w => w.Key.Handle == key.Handle).ToArray();
        return entries.Length > 0 && entries.All(w => w.Key == key) ? entries[0] : null;
    }

    internal static string? Reason(AppWindow? window, Display[] displays)
    {
        if (window is null) return "Fenêtre indisponible · F5 ou A";
        if (window.Locked != null) return window.Locked;
        if (window.State == "Réduite" && window.Position == null)
            return "Restauration incertaine · F5 ou A";
        if (window.Position is not { } p || !Layout.Accessible(displays, p))
            return "Fenêtre ou restauration hors écran · Choisis une autre fenêtre";
        return null;
    }
}

// Consulté et modifié uniquement sur le thread WPF. Aucune donnée de titre.
internal sealed class PlacementHistory
{
    private sealed record Step(Display[] Screens, Position Before, Position After);
    private readonly Dictionary<WindowKey, List<Step>> stacks = [];

    internal string? Check(Inventory data, WindowKey? selected)
    {
        var displays = Layout.Order(data);
        string? notice = null;
        foreach (var (key, stack) in stacks)
        {
            var window = Eligibility.Find(data,key);
            var step = stack[^1];
            if (step.Screens.SequenceEqual(displays) && window?.Position == step.After) continue;
            stacks.Remove(key);
            if (key == selected) notice = "Historique écarté · Fenêtre ou écrans modifiés";
        }
        return notice;
    }

    private Position Compute(Display[] displays, WindowKey key, Position now, string mode, int number)
    {
        var source = Layout.Screen(displays, now)!;
        var first = stacks.TryGetValue(key,out var stack) ? stack[0].Before : now;
        return Layout.Compute(mode,now,source,displays[number-1],first.Normal,
            Layout.Attached(displays,first.Normal) ?? source);
    }

    internal Controls Panel(Inventory data, WindowKey? selected)
    {
        if (selected is not { } key) return new(false,null,[]);
        var displays = Layout.Order(data);
        var window = Eligibility.Find(data,key);
        if (Eligibility.Reason(window,displays) is { } reason) return new(false,reason,[]);
        var previews = new Dictionary<string,Part[]>();
        for (int i = 1; i <= displays.Length; ++i)
            foreach (var mode in Layout.Modes)
                previews[$"{i}-{mode}"] = Layout.Project(
                    Compute(displays,key,window!.Position!,mode,i).Visible,displays);
        return new(stacks.ContainsKey(key),null,previews);
    }

    internal MoveRequest? Plan(Inventory data, WindowKey key, string mode, int number)
    {
        var displays = Layout.Order(data);
        var w = Eligibility.Find(data,key);
        if (Eligibility.Reason(w,displays) is not null) return null;
        var now = w!.Position!;
        if (mode == "z")
            return stacks.TryGetValue(key,out var stack)
                ? new(key,displays,now,stack[^1].Before,true) : null;
        return new(key,displays,now,Compute(displays,key,now,mode,number),false);
    }

    internal void Record(MoveResult result)
    {
        if (result.Changed is not { } after) return;
        var r = result.Request;
        if (!stacks.TryGetValue(r.Key,out var stack)) stacks[r.Key] = stack = [];
        if (r.Undo && result.Success)
        {
            stack.RemoveAt(stack.Count-1);
            if (stack.Count == 0) stacks.Remove(r.Key);
            else stack[^1] = stack[^1] with { After = after };
        }
        else if (r.Undo)
            stack[^1] = stack[^1] with { After = after }; // Retour partiel, réessai possible.
        else stack.Add(new(r.Displays,r.Before,after));
    }
}

// Même transaction pour Windows et les jeux de recette. Chaque écriture est suivie
// d'une lecture indépendante du résultat, même si l'API annonce un refus.
internal static class Placement
{
    internal static MoveResult Run(IDesktop desktop, MoveRequest r, Func<bool> active, CancellationToken token)
    {
        var data = desktop.Read(token);
        MoveResult Refuse(string message) => new(r,data,false,message);
        Position? ReadPosition()
        {
            if (!r.Displays.SequenceEqual(Layout.Order(data))) return null;
            var w = Eligibility.Find(data,r.Key);
            return Eligibility.Reason(w,r.Displays) is null && desktop.Valid(r.Key) ? w!.Position : null;
        }
        bool CanAct() => !token.IsCancellationRequested && active();
        Position? Apply(Position from, Position goal)
        {
            var observed = CanAct() ? desktop.Apply(r.Key,r.Displays,from,goal,CanAct) : null;
            data = desktop.Read(token);
            // Une intervention entre le dernier contrôle et le relevé ne nous
            // appartient pas. Ne surtout pas la corriger ou l'ajouter à la pile.
            return observed == ReadPosition() ? observed : null;
        }

        if (!CanAct()) return Refuse("Commande abandonnée · Panneau inactif");
        if (ReadPosition() != r.Before || !Layout.Accessible(r.Displays,r.Goal))
            return Refuse("Fenêtre ou écrans modifiés · Vérifie avec F5");
        if (r.Before.Matches(r.Goal,0)) return Refuse("Disposition déjà en place");
        var after = Apply(r.Before,r.Goal);
        if (after is null) return Refuse("Cible ou écran indisponible · Vérifie avec F5");
        if (after == r.Before) return Refuse("Placement refusé · Position inchangée");
        if (after.Matches(r.Goal))
            return new(r,data,true,after.Minimized != null ? "Retour vérifié · Fenêtre réduite" :
                r.Undo ? "Position rétablie" : "Placement vérifié",after);

        // Au plus un retour contrôlé. Ne jamais corriger à l'aveugle une nouvelle position.
        if (CanAct()) after = Apply(after,r.Before);
        if (after is null) return Refuse("Relevé modifié · Vérifie avec F5");
        if (after == r.Before) return Refuse("Taille ou position refusée · Position initiale rétablie");
        return new(r,data,false,"Position partielle · Z pour tenter le retour",after);
    }
}
