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
    private WindowState restoreState = WindowState.Normal;
    private readonly string initialTitle;
    private readonly string[] shortcutArgs;
    private readonly IDesktop? desktop;
    private readonly DesktopSession? session;
    private CancellationTokenSource? pending;

    public MainWindow() : this(Environment.GetCommandLineArgs()[1..], null) { }

    internal MainWindow(string[] args, IDesktop? provider)
    {
        var options = args.ToList();
        if (!options.Remove("--simulation"))
        {
            desktop = provider ?? new WindowsDesktop();
            session = new DesktopSession(desktop);
        }
        shortcutArgs = options.ToArray();
        InitializeComponent();
        initialTitle = Title;
        var area = SystemParameters.WorkArea;
        Width = Math.Min(Width, area.Width);
        Height = Math.Min(desktop is null ? Height : 792, area.Height);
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
            if (desktop is not null)
            {
                DesktopPage.Install(web, page.LocalPath);
                page = new Uri(DesktopPage.Address);
                web.WebMessageReceived += Receive;
            }
            web.NavigationStarting += (_, args) => args.Cancel = args.Uri != page.AbsoluteUri;
            // Le focusout de la V2 redessine les miniatures pendant le clic.
            // Le bouton stable reçoit l'appui et le relâchement, même sur le dessin.
            await web.AddScriptToExecuteOnDocumentCreatedAsync("""
                (() => {
                    const style = new CSSStyleSheet();
                    style.replaceSync('#tm-deux button.monitor * { pointer-events: none; }');
                    document.adoptedStyleSheets.push(style);
                })();
                """);
            if (closed) return;
            web.NavigationCompleted += (_, args) =>
            {
                if (closed) return;
                if (!args.IsSuccess)
                {
                    Fail($"Impossible de charger la V2 ({args.WebErrorStatus}).");
                    return;
                }
                if (!ready)
                {
                    ready = true;
                    Dispatcher.InvokeAsync(EnableHotKey);
                }
                if (desktop is not null) RefreshDesktop(true, null);
                RestoreFocus(this, EventArgs.Empty);
            };
            web.Navigate(page.AbsoluteUri);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            Fail("Le runtime Microsoft Edge WebView2 est requis pour lancer l’atelier.");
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
        if (warning is not null)
        {
            MessageBox.Show(this, warning +
                "\n\nL’atelier reste accessible dans la barre des tâches. Pour changer de raccourci, " +
                "relancez-le avec --raccourci Alt+Q ou une autre lettre disponible.",
                "Téléporte-moi ! · Raccourci indisponible", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState != WindowState.Minimized) restoreState = WindowState;
    }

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
            RefreshDesktop(true, origin);
        }
        if (WindowState == WindowState.Minimized) WindowState = restoreState;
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
        Post(new { type = "loading", revision, recall });
        Inventory data;
        try
        {
            data = await Task.Run(() => desktop.Read(token), token)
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
            Post(new { type = "snapshot", revision, data = view });
    }

    private void Receive(object? sender, CoreWebView2WebMessageReceivedEventArgs args)
    {
        if (closed || session is null || args.Source != DesktopPage.Address ||
            PanelView.CoreWebView2.Source != DesktopPage.Address) return;
        using var message = JsonDocument.Parse(args.WebMessageAsJson);
        var body = message.RootElement;
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("type", out var type) ||
            type.ValueKind != JsonValueKind.String || !body.TryGetProperty("revision", out var version) ||
            version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int revision) ||
            revision != session.Revision || session.Loading) return;
        if (type.GetString() == "refresh") RefreshDesktop(false, null);
        if (type.GetString() == "select" && body.TryGetProperty("id", out var choice) &&
            choice.ValueKind == JsonValueKind.Number && choice.TryGetInt32(out int id))
        {
            if (session.Select(revision, id)) Post(new { type = "selected", revision, id });
            else RefreshDesktop(false, null);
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
