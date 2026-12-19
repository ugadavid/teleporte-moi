using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Interop;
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

    public MainWindow() : this(Environment.GetCommandLineArgs()[1..], null) { }

    internal MainWindow(string[] args, IDesktop? provider, string? preferencePath = null)
    {
        preferences = preferencePath ?? Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),"TeleporteMoi","apparence.json");
        appearance = Appearance.Load(preferences);
        var options = args.ToList();
        if (!options.Remove("--simulation"))
        {
            desktop = provider ?? new WindowsDesktop();
            session = new DesktopSession(desktop);
        }
        shortcutArgs = options.ToArray();
        InitializeComponent();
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
                    Environment.SpecialFolder.LocalApplicationData), "TeleporteMoi", "AtelierV2"),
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
                toolsOpen = false;
                if (!ready)
                {
                    ready = true;
                    Dispatcher.InvokeAsync(EnableHotKey);
                }
                else SendShortcut();
                if (desktop is not null) RefreshDesktop(true, null);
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

    private void EnableHotKey()
    {
        if (closed) return;
        hotKey = new GlobalHotKey((HwndSource)PresentationSource.FromVisual(this), TogglePanel);
        var warning = hotKey.Register(shortcutArgs);
        shortcutAvailable = warning is null;
        SendShortcut();
        if (warning is not null)
        {
            MessageBox.Show(this, warning +
                "\n\nLe panneau reste accessible dans la barre des tâches. Pour changer de raccourci, " +
                "relancez-le avec --raccourci Alt+Q ou une autre lettre disponible.",
                "Téléporte-moi ! · Raccourci indisponible", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void SendShortcut() =>
        Post(new { type = "shortcut", label = hotKey?.Label, available = shortcutAvailable });

    private void TogglePanel()
    {
        if (IsActive && WindowState != WindowState.Minimized)
        {
            WindowState = WindowState.Minimized;
            return;
        }

        // Impérativement avant la restauration, l'activation et tout await.
        if (desktop is not null)
        {
            var origin = desktop.CaptureForeground();
            toolsOpen = false;
            RefreshDesktop(true, origin);
        }
        else if (toolsOpen)
        {
            toolsOpen = false;
            Post(new { type = "recall" });
        }
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        if (!IsActive && !Activate())
        {
            Title = initialTitle + " · Activation refusée par Windows, utilisez la barre des tâches";
        }
    }

    private void Post(object message)
    {
        if (!closed && PanelView.CoreWebView2.Source == DesktopPage.Address)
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
            case "hide" when fields == 1: WindowState = WindowState.Minimized; return;
            case "close" when fields == 1: Dispatcher.InvokeAsync(Close); return;
        }
        if (session is null || session.Loading || toolsOpen || !Number("revision",out var revision) ||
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
    }

    private void ClosePanel(object? sender, EventArgs e)
    {
        PanelView.Dispose();
    }
}
