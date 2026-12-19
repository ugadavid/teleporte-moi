using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace TeleporteMoi;

public partial class MainWindow : Window
{
    private bool ready;
    private bool closed;
    private GlobalHotKey? hotKey;
    private readonly string preferences;
    private Appearance appearance;
    private volatile bool toolsOpen;
    private bool shortcutAvailable;
    private readonly string initialTitle;
    private readonly string[] shortcutArgs;
    private readonly IDesktop? desktop;
    private readonly DesktopSession? session;
    private CancellationTokenSource? pending;
    private volatile int context;
    private sealed record Wake(WindowKey Key, int Input, long Start, int Revision);
    private Wake? wake;
    private readonly SemaphoreSlim operations = new(1,1);

    private readonly StartupSettings startup;
    private readonly string profile;
    private NotificationIcon? tray;
    internal NotificationIcon? Tray => tray;
    internal bool HasTray => tray?.Available == true;
    private WindowKey? firstOrigin;
    private string firstPage = "panel";
    private readonly List<string> firstKeys = [];

    internal MainWindow(string[] args, IDesktop? provider, string? preferencePath = null,
        StartupSettings? settings = null)
    {
        startup = settings ?? new(false);
        profile = startup.Installed ? "" : preferencePath != null ? "Banc" :
            args.Contains("--simulation") ? "Simulation" : "Developpement";
        preferences = preferencePath ?? Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),"TeleporteMoi",profile,"apparence.json");
        appearance = Appearance.Load(preferences);
        var options = args.ToList();
        if (!options.Remove("--simulation"))
        {
            desktop = provider ?? new WindowsDesktop();
            session = new DesktopSession(desktop);
        }
        shortcutArgs = options.ToArray();
        InitializeComponent();
        PreviewKeyDown += StoreFirstKey;
        PanelView.Focusable = false;
        PanelView.DefaultBackgroundColor = System.Drawing.Color.Transparent;
        Deactivated += async (_,_) =>
        {
            // Certaines applications (Bloc-notes) s'activent spontanément malgré
            // SW_SHOWNOACTIVATE. Une seule reprise par le panneau pendant le réveil,
            // uniquement sans nouvelle entrée et si c'est la cible exacte qui l'a pris.
            var attempt = wake;
            wake = null;
            if (attempt == null || Native.GetForegroundWindow() != attempt.Key.Handle)
            {
                Suspend();
                return;
            }
            // Laisser WPF terminer WM_ACTIVATE avant de redonner le clavier à WebView2.
            int epoch = context;
            await Task.Delay(20);
            if (closed || context != epoch || session?.Revision != attempt.Revision) return;
            if (WindowState != WindowState.Minimized && session.Target == attempt.Key &&
                Environment.TickCount64 - attempt.Start < 300 && desktop!.Valid(attempt.Key) &&
                Native.InputTick() == attempt.Input && Native.GetForegroundWindow() == attempt.Key.Handle &&
                Activate()) return;
            Suspend();
        };
        initialTitle = Title;
        var area = SystemParameters.WorkArea;
        Width = Math.Min(Width, area.Width);
        Height = Math.Min(Height, area.Height);
    }

    private void Suspend()
    {
        ++context;
        firstKeys.Clear();
        firstOrigin = null;
        if (ready && session is not null) Post(new { type = "suspend", context, session.Loading });
    }

    private async void OpenPanel(object sender, RoutedEventArgs e)
    {
        Loaded -= OpenPanel;
        var page = new Uri(Path.Combine(AppContext.BaseDirectory, "teleporte-moi-v2-autonome.html"));
        if (!File.Exists(page.LocalPath))
        {
            Fail("La maquette V2 est absente. Recompilez l’atelier.");
            return;
        }

        try
        {
            PanelView.CreationProperties = new CoreWebView2CreationProperties
            {
                UserDataFolder = Path.Combine(Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData), "TeleporteMoi", profile, "AtelierV2"),
                IsInPrivateModeEnabled = true
            };
            await PanelView.EnsureCoreWebView2Async();
            if (closed) return;

            var web = PanelView.CoreWebView2;
            web.Settings.AreDefaultContextMenusEnabled = false;
            web.Settings.AreBrowserAcceleratorKeysEnabled = false;
            web.Settings.IsZoomControlEnabled = false;
            web.Settings.IsPinchZoomEnabled = false;
            web.Settings.IsStatusBarEnabled = false;
            web.Settings.IsGeneralAutofillEnabled = false;
            PanelView.ZoomFactor = 1;
            web.NewWindowRequested += (_, args) => args.Handled = true;
            DesktopPage.Install(web,page.LocalPath,desktop is null,() => appearance);
            page = new Uri(DesktopPage.Address);
            web.WebMessageReceived += Receive;
            web.NavigationStarting += (_, args) => args.Cancel = args.Uri != page.AbsoluteUri;
            web.ContainsFullScreenElementChanged += (_,_) =>
            {
                if (web.ContainsFullScreenElement) _ = web.ExecuteScriptAsync("document.exitFullscreen()");
            };
            web.NavigationCompleted += (_, args) =>
            {
                if (closed) return;
                if (!args.IsSuccess)
                {
                    Fail($"Impossible de charger la palette ({args.WebErrorStatus}).");
                    return;
                }
                ready = true;
                PanelView.Focusable = true;
                PreviewKeyDown -= StoreFirstKey;
                SendShortcut();
                if (IsVisible) Present();
                RestoreFocus(this, EventArgs.Empty);
            };
            web.Navigate(page.AbsoluteUri);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            Fail("Le runtime Microsoft Edge WebView2 Evergreen est introuvable. " +
                 "Installez la version x64 depuis le site officiel de Microsoft puis relancez Téléporte-moi !\n\n" +
                 "https://developer.microsoft.com/microsoft-edge/webview2/#download");
        }
        catch (Exception ex)
        {
            Fail($"Échec du démarrage de WebView2. {ex.Message}");
        }
    }

    private void EnableResident(HwndSource source)
    {
        hotKey = new GlobalHotKey(source, TogglePanel);
        shortcutAvailable = hotKey.Register(shortcutArgs) is null;
        tray = new NotificationIcon(source,shortcutAvailable ? hotKey.Label! : "Rappel indisponible", page =>
        {
            if (page == "exit") Dispatcher.InvokeAsync(Close);
            else if (page == "tray")
            {
                SendShortcut();
                if (!HasTray && !IsVisible) Reveal();
            }
            else Reveal(null,page);
        });
    }

    private void SendShortcut() =>
        Post(new { type = "shortcut", label = hotKey?.Label, available = shortcutAvailable, tray = HasTray });

    private void TogglePanel()
    {
        if (IsVisible && Native.GetForegroundWindow() == new WindowInteropHelper(this).Handle &&
            WindowState != WindowState.Minimized) HidePanel();
        else Reveal(desktop?.CaptureForeground()); // avant Show, Activate et toute attente
    }

    internal void HidePanel()
    {
        Suspend();
        wake = null;
        firstPage = "panel";
        pending?.Cancel();
        if (!HasTray)
        {
            WindowState = WindowState.Minimized;
            return;
        }
        Hide();
        WindowState = WindowState.Normal;
    }

    internal void Reveal(WindowKey? origin = null, string page = "panel")
    {
        if (closed) return;
        Suspend();
        firstOrigin = origin;
        firstPage = page;
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        if (!IsVisible) Show();
        // Lors d'un premier Show après EnsureHandle, WPF peut déjà considérer
        // le panneau actif alors que Windows laisse le clavier à l'application source.
        if (Native.GetForegroundWindow() != new WindowInteropHelper(this).Handle && !Activate())
            Title = initialTitle + " · Activation refusée par Windows, cliquez sur le panneau";
        else if (!ready) Keyboard.Focus(this);
        else RestoreFocus(this,EventArgs.Empty);
        if (ready) Present();
    }

    private void Present()
    {
        toolsOpen = firstPage != "panel";
        if (desktop is not null) RefreshDesktop(true,firstOrigin);
        Post(new { type = "view", page = firstPage, keys = firstKeys.ToArray() });
        firstOrigin = null;
        firstPage = "panel";
        firstKeys.Clear();
    }

    // Entre WM_HOTKEY et la première navigation, ne retenir que les commandes
    // du panneau actif. Le changement de contexte vide cette liste bornée.
    private void StoreFirstKey(object sender, KeyEventArgs e)
    {
        if (!IsActive || !IsVisible || ready || e.IsRepeat || firstKeys.Count >= 12 ||
            (Keyboard.Modifiers & ~ModifierKeys.Shift) != 0) return;
        string? command = e.Key switch
        {
            >= Key.D1 and <= Key.D9 => "Digit" + (e.Key-Key.D0),
            >= Key.NumPad1 and <= Key.NumPad9 => "Digit" + (e.Key-Key.NumPad0),
            Key.Space => " ",
            Key.F1 or Key.F2 or Key.F3 or Key.F5 or Key.Escape or Key.A or Key.B or Key.W or Key.T or
                Key.Q or Key.S or Key.D or Key.F or Key.G or Key.C or Key.Z => e.Key.ToString(),
            _ => null
        };
        if (command == null) return;
        firstKeys.Add(command);
        e.Handled = true;
    }

    private void Post(object message)
    {
        if (ready && !closed && PanelView.CoreWebView2.Source == DesktopPage.Address)
            PanelView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(message, JsonSerializerOptions.Web));
    }

    private async void RefreshDesktop(bool recall, WindowKey? origin)
    {
        if (closed || session is null || desktop is null) return;
        pending?.Cancel();
        using var request = new CancellationTokenSource();
        var token = request.Token;
        pending = request;
        int revision = session.Begin(recall, origin);
        Post(new { type = "loading", revision, recall, context });
        Inventory data;
        try
        {
            data = await Task.Run(() =>
            {
                operations.Wait(token);
                try { return desktop.Read(token); }
                finally { operations.Release(); }
            }, token)
                .WaitAsync(TimeSpan.FromSeconds(5), token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
        catch (Exception)
        {
            request.Cancel();
            // Ni exception native ni métadonnées dans les journaux ou la page.
            data = new([], [], true);
        }
        finally
        {
            if (pending == request) pending = null;
        }
        if (!closed && session.Complete(revision, data) is { } view)
            SendView(view,session.Notice,recall || session.Notice is null);
    }

    private void SendView(DesktopView view, string? message, bool success, bool selected = false)
    {
        Post(new { type = "snapshot", revision = session!.Revision, data = view, message, success, selected, context });
    }

    private void Receive(object? sender, CoreWebView2WebMessageReceivedEventArgs args)
    {
        if (closed || args.Source != DesktopPage.Address ||
            PanelView.CoreWebView2.Source != DesktopPage.Address) return;
        var json = args.WebMessageAsJson;
        if (json.Length > 256) return;
        using var message = JsonDocument.Parse(json);
        var body = message.RootElement;
        bool Number(string name, out int value)
        {
            value = 0;
            return body.TryGetProperty(name,out var field) && field.ValueKind == JsonValueKind.Number &&
                field.TryGetInt32(out value);
        }
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("type", out var type) ||
            type.ValueKind != JsonValueKind.String) return;
        int fields = body.EnumerateObject().Count();
        switch (type.GetString())
        {
            case "size" when fields == 5 && Number("height",out int height) && height is >= 60 and <= 20000 &&
                    Number("left",out int left) && left is >= 0 and <= 640 &&
                    Number("top",out int top) && top is >= 0 and <= 160 &&
                    Number("header",out int header) && header is >= 20 and <= 200:
                contentHeight = height;
                toolsLeft = left;
                toolsTop = top;
                headerHeight = header;
                FitPanel(centerAfterTools);
                if (!toolsOpen) centerAfterTools = false;
                Shadow.Visibility = Visibility.Visible;
                return;
            case "settings" when fields == 3 && Number("amount",out int amount) &&
                    amount is >= 0 and <= Appearance.Maximum && body.TryGetProperty("theme",out var theme) &&
                    theme.ValueKind == JsonValueKind.String && Appearance.Known(theme.GetString()):
                appearance = new(theme.GetString()!,amount);
                if (!appearance.Save(preferences)) Post(new { type = "unsaved" });
                return;
            case "tools" when fields == 2 && body.TryGetProperty("open",out var open) &&
                    open.ValueKind is JsonValueKind.True or JsonValueKind.False:
                toolsOpen = open.GetBoolean();
                if (toolsOpen && session is { Loading:true }) Suspend();
                return;
            case "center" when fields == 1 && toolsOpen:
                centerAfterTools = true;
                FitPanel(true);
                return;
            case "hide" when fields == 1: HidePanel(); return;
            case "startup" when fields == 1 && toolsOpen && IsVisible:
                Post(new { type = "startup", data = startup.Update() });
                return;
            case "startup" when fields == 3 && toolsOpen && IsVisible && IsActive &&
                    body.TryGetProperty("choice",out var choice) && choice.ValueKind == JsonValueKind.String &&
                    choice.GetString() is "login" or "background" &&
                    body.TryGetProperty("enabled",out var enabled) &&
                    enabled.ValueKind is JsonValueKind.True or JsonValueKind.False:
                Post(new { type = "startup", data = startup.Update(choice.GetString(),enabled.GetBoolean()) });
                return;
        }
        if (!IsVisible || session is null || session.Loading || toolsOpen || !Number("revision",out var revision) ||
            revision != session.Revision || !Number("context",out int epoch) || epoch != context) return;
        if (type.GetString() == "refresh" && fields == 3) RefreshDesktop(false,null);
        if (!Number("id",out int id)) return;
        if (type.GetString() == "select" && fields == 4)
        {
            if (session.Select(revision,id)) SendView(session.Redraw(),null,true,true);
            else SendView(session.Redraw(),"Fenêtre indisponible · F5 ou A",false);
        }
        if (type.GetString() != "move" || fields != 6 || !Number("screen",out int screen) ||
            !body.TryGetProperty("mode",out var mode) || mode.ValueKind != JsonValueKind.String ||
            session.Prepare(revision,id,mode.GetString()!,screen) is not { } request) return;
        if (!desktop!.PanelInFront(new WindowInteropHelper(this).Handle) || WindowState == WindowState.Minimized)
        {
            SendView(session.Redraw(),"Commande abandonnée · Panneau inactif",false);
            return;
        }
        MoveTarget(request);
    }

    private async void MoveTarget(MoveRequest request)
    {
        var epoch = context;
        var handle = new WindowInteropHelper(this).Handle;
        int revision = session!.Begin(false,null);
        if (request.Before.Minimized != null && desktop is WindowsDesktop && Native.InputTick() is int tick)
            wake = new(request.Key,tick,Environment.TickCount64,revision);
        using var source = new CancellationTokenSource();
        pending = source;
        var token = source.Token;
        bool Active() => !toolsOpen && context == epoch && desktop!.PanelInFront(handle);
        try
        {
            var result = await Task.Run(() =>
            {
                operations.Wait(token);
                try { return Placement.Run(desktop!,request,Active,token); }
                finally { operations.Release(); }
            },token).WaitAsync(TimeSpan.FromSeconds(6),token);
            if (!closed && session.Finish(revision,result) is { } view)
                SendView(view,result.Message,result.Success && context == epoch);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception)
        {
            source.Cancel();
            if (!closed && session.Revision == revision)
            {
                Post(new { type = "suspend", context, loading = true });
                RefreshDesktop(false,null);
            }
        }
        finally
        {
            if (wake?.Revision == revision) wake = null;
            if (pending == source) pending = null;
        }
    }

    private void RestoreFocus(object? sender, EventArgs e)
    {
        Title = initialTitle;
        // Attendre la fin de l’activation WPF sans voler le focus à une autre application.
        if (!ready) return;
        Dispatcher.InvokeAsync(() =>
        {
            if (!closed && IsActive) PanelView.Focus();
        }, DispatcherPriority.Input);
    }

    private void Fail(string message)
    {
        if (closed) return;
        MessageBox.Show(this, message, Title, MessageBoxButton.OK, MessageBoxImage.Error);
        Close();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (e.Cancel) return;
        closed = true;
        pending?.Cancel();
        hotKey?.Dispose();
        tray?.Dispose();
    }

    private void ClosePanel(object? sender, EventArgs e)
    {
        PanelView.Dispose();
    }
}
