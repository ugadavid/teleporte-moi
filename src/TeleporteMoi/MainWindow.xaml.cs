using System.ComponentModel;
using System.IO;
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

    public MainWindow()
    {
        InitializeComponent();
        initialTitle = Title;
        var area = SystemParameters.WorkArea;
        Width = Math.Min(Width, area.Width);
        Height = Math.Min(Height, area.Height);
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
            web.NavigationStarting += (_, args) => args.Cancel = new Uri(args.Uri) != page;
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
                    // Sortir du rappel WebView2 avant tout éventuel dialogue.
                    Dispatcher.InvokeAsync(EnableHotKey);
                }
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
        var warning = hotKey.Register(Environment.GetCommandLineArgs()[1..]);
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

        if (WindowState == WindowState.Minimized) WindowState = restoreState;
        if (!IsActive && !Activate())
        {
            Title = initialTitle + " · Activation refusée par Windows, utilisez la barre des tâches";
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
        hotKey?.Dispose();
    }

    private void ClosePanel(object? sender, EventArgs e)
    {
        PanelView.Dispose();
    }
}
