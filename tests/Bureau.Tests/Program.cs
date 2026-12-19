using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TeleporteMoi;

internal sealed class Fixture(int count) : IDesktop
{
    internal static WindowKey Key(int id) => new(id, 17, 26, 42, "Atelier");
    internal const string Literal = "L’été « A & B » \"<img src=x onerror=alert(1)>\"";
    internal bool Available = true;
    internal int Delay;
    internal string? Scenario;
    private int reads;
    internal readonly Dictionary<WindowKey, Position> Positions = [];
    internal int Writes;
    internal Func<int,Position,Position?>? Effect;
    internal List<Display>? Screens;
    public Position? Apply(WindowKey key, Display[] displays, Position before, Position goal, Func<bool> active)
    {
        if (!active()) return null;
        ++Writes;
        var after = Effect == null ? goal : Effect(Writes,goal);
        if (after != null)
        {
            Positions[key] = after;
            if (Scenario != null) Console.WriteLine($"write {key.Handle}");
        }
        return after ?? before;
    }
    internal WindowKey? Origin;
    public WindowKey? CaptureForeground() => Origin;
    public bool PanelInFront(nint panel) => true;
    public bool Valid(WindowKey key) => Available && key == Key((int)key.Handle)
        && !(Scenario == "refus" && reads >= 2 && key == Key(10));

    public Inventory Read(CancellationToken token)
    {
        if (Delay != 0 && token.WaitHandle.WaitOne(Delay)) token.ThrowIfCancellationRequested();
        List<Display> displays = [new(1, new(0,0,1920,1080), new(0,0,1920,1040), true, 125)];
        if (count >= 2) displays.Add(new(2, new(-1600,180,1600,900), new(-1560,180,1560,900), false, 100));
        if (count >= 3) displays.Add(new(3, new(1920,-520,1080,1920), new(1920,-460,1080,1860), false, 150));
        for (int i = 4; i <= count; i++)
            displays.Add(new(i, new(3000+(i-4)*1000,0,1000,700), new(3000+(i-4)*1000,0,1000,660), false, 100));
        var data = new Inventory(Screens ?? displays, [
            new(Key(1), "Bloc-notes", "Orion", "Normale", new(360,120,980,590)),
            new(Key(2), "Bloc-notes", "Orion", "Normale", new(-350,280,1000,600)),
            new(Key(3), "Explorateur", "Atlas", "Normale", new(-1370,260,1090,680)),
            new(Key(4), "Chrome", "Carnet de voyage", "Agrandie", new(1920,-460,1080,1860)),
            new(Key(5), "Plume", "Prologue", "Réduite", null, 1,
                new(360,180,960,520), new(353,180,974,527), RestoreMaximized:true),
            new(Key(6), "Plume", "", "Normale", new(-2300,15,470,510)),
            new(Key(7), "Edge", Literal, "Réduite", null, 1),
            new(Key(8), "Explorateur", "Montagne · " + new string('É', 400), "Réduite", null, 1),
            new(Key(9), "Plume", "Nocturne", "Normale", new(1150,400,700,600)),
            new(Key(10), "Chrome", "Éphémérides", "Réduite", null, 1,
                new(360,180,960,520), new(353,180,974,527)),
            new(Key(11), "Explorateur", "Gravures", "Normale", new(-400,890,800,150)),
            new(Key(12), "Plume", "Fin de la visite", "Réduite", null, 1)
        ]);
        for (int i=0; i<data.Windows.Count; ++i)
        {
            var w = data.Windows[i];
            if (Positions.TryGetValue(w.Key,out var p))
                data.Windows[i] = w with {
                    Frame=p.Minimized == null ? p.Visible : null, Normal=p.Normal, RestoreOuter=p.RestoreOuter,
                    RestoreScreen=p.Minimized?.Screen ?? 0, RestoreMaximized=p.Minimized?.RestoreMaximized ?? false,
                    State=p.Minimized != null ? "Réduite" : p.Maximized ? "Agrandie" : "Normale"
                };
        }
        ++reads;
        if (Scenario != null && reads == 2)
        {
            Console.WriteLine("pause");
            if (Console.ReadLine() != "suite") throw new OperationCanceledException();
            token.ThrowIfCancellationRequested();
        }
        if ((Scenario == null && reads == 3) || (Scenario == "inverse" && reads >= 2))
            data.Windows.Reverse();
        if (Scenario == "fermee" && reads >= 2) data.Windows.RemoveAll(w => w.Key == Key(10));
        return data;
    }
}

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args is ["--resident"])
        {
            Resident.Run();
            return;
        }
        if (args is ["--discret"])
        {
            var app = new Application();
            var panel = new MainWindow([],new Fixture(3),
                System.IO.Path.Combine(Environment.CurrentDirectory,"apparence.json"));
            new System.Windows.Interop.WindowInteropHelper(panel).EnsureHandle();
            panel.PreviewKeyDown += (_,e) =>
            {
                if (e.Key != Key.F9 || e.IsRepeat) return;
                e.Handled = true;
                var p = panel.PointToScreen(new Point(120,90));
                panel.Dispatcher.InvokeAsync(() => panel.Tray!.Popup((int)p.X,(int)p.Y));
            };
            app.Run();
            return;
        }
        if (args is ["--renard"])
        {
            var app = new Application();
            var panel = new MainWindow(["--simulation"],null);
            new System.Windows.Interop.WindowInteropHelper(panel).EnsureHandle();
            if (!panel.HasTray || panel.IsVisible) throw new Exception("Démarrage invisible");
            panel.Tray!.Remove();
            if (panel.HasTray) throw new Exception("Suppression");
            panel.Tray.Restore();
            if (!panel.HasTray || panel.IsVisible) throw new Exception("Restauration");
            if (!StartupSettings.Disabled(new byte[]{3}) || StartupSettings.Disabled(new byte[]{2}))
                throw new Exception("État Windows");
            panel.Close();
            Console.WriteLine("OK · démarrage invisible, icône et état Windows");
            return;
        }
        if (args is ["--palette"] or ["--palette","--agrandir"] or ["--palette","--cycle"])
        {
            var app = new Application();
            var panel = new MainWindow(["--simulation","--raccourci","Alt+Q"],null,
                System.IO.Path.Combine(Environment.CurrentDirectory,"apparence.json"));
            if (args is [_, "--agrandir"])
            {
                panel.PanelView.CoreWebView2InitializationCompleted += (_,e) =>
                {
                    if (e.IsSuccess) panel.PanelView.CoreWebView2.NavigationCompleted += (_,_) =>
                        SystemCommands.MaximizeWindow(panel);
                };
            }
            if (args is [_, "--cycle"])
            {
                // Commandes WPF sur la seule fenêtre de simulation créée par ce processus.
                panel.Loaded += async (_,_) =>
                {
                    if (await Task.Run(Console.ReadLine) != "agrandir") return;
                    SystemCommands.MaximizeWindow(panel);
                    if (await Task.Run(Console.ReadLine) != "reduire") return;
                    SystemCommands.MinimizeWindow(panel);
                    if (await Task.Run(Console.ReadLine) != "restaurer") return;
                    if (panel.IsVisible || !panel.HasTray) throw new Exception("Échec du masquage");
                    panel.Reveal();
                    Console.WriteLine($"Rappel visible {panel.IsVisible} · actif {panel.IsActive}");
                };
            }
            app.Run(panel);
            return;
        }
        if (args is ["--fenetres"])
        {
            // Deux fenêtres Windows de test, sans ouverture de fichier ni interaction externe.
            var app = new Application();
            foreach (var name in new[] { "Orion", "Lyre" })
            {
                var window = new Window {
                    Width = 535, Height = 390, Title = "TM004 " + name,
                    Left = name == "Orion" ? 114 : 1160, Top = name == "Orion" ? 131 : 275,
                    Content = new TextBlock { Text = name + "\nF6 · Titre commun ou initial\nF7 · Décaler\nF8 · Agrandir ou restaurer\nF9 · Réduire\nF11 · Largeur minimale de 1 100 ou libre", Margin = new(25) }
                };
                window.KeyDown += (_, e) => {
                    if (e.Key == Key.F6)
                        window.Title = window.Title == "TM004 Duo" ? "TM004 " + name : "TM004 Duo";
                    if (e.Key == Key.F7) window.Left += 36;
                    if (e.Key == Key.F8) window.WindowState = window.WindowState == WindowState.Normal
                        ? WindowState.Maximized : WindowState.Normal;
                    if (e.Key == Key.F9) window.WindowState = WindowState.Minimized;
                    if (e.Key == Key.F11) window.MinWidth = window.MinWidth == 0 ? 1100 : 0;
                };
                window.Show();
            }
            app.Run();
            return;
        }
        if (args is ["--file", var scenario])
        {
            var app = new Application();
            var panel = new MainWindow([],new Fixture(3) { Scenario = scenario },
                System.IO.Path.Combine(Environment.CurrentDirectory,"apparence.json"));
            panel.PanelView.CoreWebView2InitializationCompleted += (_,e) =>
            {
                if (!e.IsSuccess) return;
                panel.PanelView.CoreWebView2.WebMessageReceived += (_,m) =>
                {
                    using var json = JsonDocument.Parse(m.WebMessageAsJson);
                    var msg = json.RootElement;
                    if (msg.TryGetProperty("id",out var id))
                        Console.WriteLine($"{msg.GetProperty("type").GetString()} {id}");
                };
            };
            app.Run(panel);
            return;
        }
        if (args is ["--demo", var size])
        {
            var fixture = new Fixture(int.Parse(size)) { Delay = 280 };
            new Application().Run(new MainWindow([], fixture,
                System.IO.Path.Combine(Environment.CurrentDirectory,"apparence.json")));
            return;
        }
        PlacementTests.Run();
        static void Check(bool test, string label)
        {
            if (!test) throw new Exception(label);
        }
        var work = new RectPx(-1440,60,1440,840);
        Check(MainWindow.FitBounds(work,new(0,0,656,700),new(1.5,1.5),688,false)==
            new RectPx(-984,60,984,840),"repli sur portrait à 150 %");
        Check(MainWindow.FitBounds(new(0,0,800,600),new(-1400,0,656,700),new(2,2),500,false)==
            new RectPx(0,0,800,600),"écran retiré et DPI 200 %");
        Check(MainWindow.FitBounds(work,default,new(1.25,1.25),312,true)==
            new RectPx(-1130,275,820,410),"recentrage à 125 %");
        Console.WriteLine("OK · zone utile, changement de moniteur, 125/150/200 % et recentrage");
        foreach (var count in new[] { 1, 2, 3, 10 })
        {
            var fixture = new Fixture(count);
            var app = new DesktopSession(fixture);
            var data = fixture.Read(default);
            var view = app.Complete(app.Begin(true, null),data)!;
            int center = count == 1 ? 1 : 2;
            var w = view.Windows;
            Check(view.Screens.Length == count && view.Target == null, "lancement sans cible");
            Check(view.Screens[center-1].Primary && view.Screens[center-1].Scale == 125, "principal");
            Check(w[1].Parts.Last() == new Part(center,new(0,280,650,600)) && w[1].Screen == center, "droite");
            Check(w[0].Title == w[1].Title && w[0].Id != w[1].Id, "homonymes");
            Check(w[4].State == "Réduite" && w[4].Screen == center && w[4].Parts.Length == 0, "réduite");
            Check(w[5].Title == "Sans titre" && w[5].State == "Hors écran" && w[5].Screen == null, "hors écran");
            if (count >= 2)
            {
                Check(w[1].Parts.First() == new Part(1,new(1250,100,350,600)) && w[1].Parts.Length == 2, "gauche");
                Check(w[10].Screen == 1 && w[10].Parts.Length == 2, "départage");
                Check(view.Screens[0].Work == new RectPx(40,0,1560,900), "barre à gauche");
            }
            if (count >= 3)
            {
                Check(view.Screens[2].Orientation == "Portrait" && view.Screens[2].Scale == 150, "portrait");
                Check(w[3].Parts.Single() == new Part(3,new(0,60,1080,1860)), "agrandie");
            }
            string json = JsonSerializer.Serialize(view, JsonSerializerOptions.Web);
            foreach (var key in new[] {"handle","started","thread","process","key","class"})
                Check(!json.Contains("\""+key+"\":"), "champ natif dans la vue");

            var old = app.Begin(true, Fixture.Key(1));
            var recent = app.Begin(true, Fixture.Key(2));
            Check(!app.Select(old,1) && !app.Select(recent,1), "périmé ou occupé");
            Check(app.Complete(recent,data)!.Target == 2, "dernier rappel");
            Check(app.Select(recent,1) && app.Origin == Fixture.Key(2) && app.Target == Fixture.Key(1), "sélection");
            Check(app.Complete(old,data) == null && app.Target == Fixture.Key(1), "réponse tardive");
            data.Windows.Reverse();
            data.Windows.Add(data.Windows.Last());
            view = app.Complete(app.Begin(false,null),data)!;
            Check(view.Target == 1 && view.Windows.Length == 12, "F5, ordre et dédoublonnage");
            fixture.Available = false;
            Check(!app.Select(app.Revision,2) && app.Complete(app.Begin(false,null),data)!.Target == null, "disparition");
            fixture.Available = true;
            data.Windows.Add(data.Windows.Last() with { Key = Fixture.Key(1) with { Started = 100 } });
            view = app.Complete(app.Begin(true,Fixture.Key(1)),data)!;
            Check(view.Target == null && view.Windows.Length == 11, "ambiguïté");
            data.Windows.RemoveRange(11,2);
            Check(app.Complete(app.Begin(true,Fixture.Key(1)),data)!.Target == null, "réemploi");
            Console.WriteLine($"OK · {count} écran(s), intersections, identités, révisions et données transmises");
        }
        foreach (var name in new[]{"WorkerW","Progman","Shell_TrayWnd","Shell_SecondaryTrayWnd","#32768"})
            Check(!WindowsDesktop.Relevant(name,0,0,false), "shell");
        Check(!WindowsDesktop.Relevant("X",0,0x80,false) && !WindowsDesktop.Relevant("X",0,0x08000000,false)
            && !WindowsDesktop.Relevant("X",0x40000000,0,false) && !WindowsDesktop.Relevant("X",0,0,true)
            && WindowsDesktop.Relevant("#32770",0,0,true), "styles et dialogues");
        try { DesktopPage.Compose([0]); throw new Exception("intégrité"); }
        catch (System.IO.InvalidDataException) { }
        Console.WriteLine("OK · filtres et rejet d'un document altéré");
    }
}
