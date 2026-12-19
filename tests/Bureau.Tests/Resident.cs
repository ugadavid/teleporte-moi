using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using TeleporteMoi;

internal static class Resident
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    private static extern int RegisterWindowMessageW(string message);

    internal static void Run()
    {
        var app = new Application();
        var fixture = new Fixture(3) { Origin = Fixture.Key(1), Delay = 200 };
        var panel = new MainWindow([],fixture,System.IO.Path.Combine(Environment.CurrentDirectory,"banc.json"));
        var hwnd = new WindowInteropHelper(panel).EnsureHandle();
        var source = HwndSource.FromHwnd(hwnd);
        var tray = panel.Tray!;
        // Appels en mémoire sur la seule instance du banc. Aucun message à Explorer.
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        void Notify(int message,int code=0) => typeof(NotificationIcon).GetMethod("Receive",flags)!
            .Invoke(tray,[hwnd,message,(nint)0,(nint)(0x10000 | code),false]);
        void Toggle() => typeof(MainWindow).GetMethod("TogglePanel",flags)!.Invoke(panel,null);
        void KeyDown(Key key) => panel.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice,source,0,key)
            { RoutedEvent=Keyboard.PreviewKeyDownEvent });
        async Task Exercise()
        {
            tray.Remove();
            Notify(RegisterWindowMessageW("TaskbarCreated"));
            if (panel.IsVisible || !panel.HasTray) throw new Exception("Retour de l'icône");
            Toggle();
            if (!panel.IsActive || panel.PanelView.CoreWebView2 != null) throw new Exception("Départ à froid");
            KeyDown(Key.D3);
            KeyDown(Key.D);
            KeyDown(Key.Z);
            for (int i=0; i<120 && fixture.Writes<2; ++i) await Task.Delay(60);
            if (fixture.Writes!=2 || fixture.Positions[Fixture.Key(1)].Visible != new RectPx(360,120,980,590))
                throw new Exception("Première séquence à froid");
            Console.WriteLine("OK · rappel, 3 D Z avant WebView2, deux écritures fictives et retour");
            panel.HidePanel();
            Notify(0x8001,0x400); // NIN_SELECT
            Notify(0x8001,0x400);
            if (!panel.IsVisible) throw new Exception("Deux sélections");
            await Task.Delay(450);
            if (!(await panel.PanelView.CoreWebView2!.ExecuteScriptAsync("document.querySelector('#tname').textContent")).Contains("avec A"))
                throw new Exception("Une cible a été conservée");
            panel.HidePanel();
            Notify(0x8001,0x401); // NIN_KEYSELECT
            if (!panel.IsVisible || !panel.HasTray) throw new Exception("Sélection clavier");
            await panel.PanelView.CoreWebView2.ExecuteScriptAsync(
                "for (const key of ['A','1','D']) document.dispatchEvent(new KeyboardEvent('keydown',{key,code:key==='1'?'Digit1':key}))");
            panel.HidePanel();
            Notify(0x8001,0x400);
            await Task.Delay(950);
            if (fixture.Writes!=2) throw new Exception("Écriture après masquage");
            Console.WriteLine("OK · TaskbarCreated, sélection, clavier, aucune cible et aucune reprise après masquage");
            panel.Close();
        }
        app.Dispatcher.InvokeAsync(async () => {
            try { await Exercise(); }
            catch(Exception e) { Console.Error.WriteLine(e); Environment.ExitCode = 1; panel.Close(); }
        });
        app.Run();
    }
}
