using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace TeleporteMoi;

public partial class MainWindow
{
    private int contentHeight = 644;
    private int toolsLeft, toolsTop, headerHeight;
    private bool dragging, centerAfterTools;

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int width, int height, uint flags);

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        source.AddHook(PanelMessage);
        EnableResident(source);
        DpiChanged += (_,_) => Dispatcher.InvokeAsync(() => FitPanel());
        PreviewMouseLeftButtonDown += StartDrag;
        FitPanel(true);
    }

    private nint PanelMessage(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        const int systemCommand = 0x112, maximize = 0xf030, minimize = 0xf020, displayChanged = 0x7e, settingsChanged = 0x1a;
        if (message == systemCommand && (wParam & 0xfff0) == minimize && HasTray)
        {
            handled = true;
            HidePanel();
        }
        if (message == systemCommand && (wParam & 0xfff0) == maximize)
            handled = true;
        if (message is displayChanged or settingsChanged) Dispatcher.InvokeAsync(() => FitPanel());
        return 0;
    }

    private void StartDrag(object sender, MouseButtonEventArgs e)
    {
        var p = e.GetPosition(PanelView);
        if (p.Y < 0 || p.Y >= headerHeight || (p.Y >= toolsTop && p.X >= toolsLeft)) return;
        e.Handled = true;
        if (e.ClickCount != 1 || Mouse.LeftButton != MouseButtonState.Pressed) return;
        centerAfterTools = false;
        dragging = true;
        try { DragMove(); }
        finally { dragging = false; FitPanel(); }
    }

    private void FitPanel(bool center = false)
    {
        if (closed || dragging || WindowState != WindowState.Normal) return;
        var hwnd = new WindowInteropHelper(this).Handle;
        var info = new Native.MonitorInfo { Size = Marshal.SizeOf<Native.MonitorInfo>() };
        if (hwnd == 0 || !Native.GetMonitorInfoW(Native.MonitorFromWindow(hwnd,2),ref info) ||
            !Native.GetWindowRect(hwnd,out var rect)) return;
        var work = info.Work.Pixels;
        // WebView2 à zoom 1, une unité CSS par DIP. Le moniteur donne des pixels physiques.
        var scale = VisualTreeHelper.GetDpi(this);
        // Garder une surface de composition stable en passant d'une vue à l'autre.
        // Seule la fenêtre native adopte la hauteur du contenu, le Canvas la découpe.
        PanelView.Height = Math.Max(1,Math.Floor(work.Height/scale.DpiScaleY)-16);
        var target = FitBounds(work,rect.Pixels,scale,contentHeight,center);
        if (rect.Pixels != target)
            SetWindowPos(hwnd,0,target.X,target.Y,target.Width,target.Height,0x14); // SWP_NOZORDER | SWP_NOACTIVATE
    }

    internal static RectPx FitBounds(RectPx work, RectPx current, DpiScale scale, int contentHeight, bool center)
    {
        int width = Math.Min(work.Width,(int)Math.Ceiling(656*scale.DpiScaleX));
        int height = Math.Min(work.Height,(int)Math.Ceiling((contentHeight+16)*scale.DpiScaleY));
        int x = center ? work.X+(work.Width-width)/2 : Math.Clamp(current.X,work.X,work.X+work.Width-width);
        int y = center ? work.Y+(work.Height-height)/2 : Math.Clamp(current.Y,work.Y,work.Y+work.Height-height);
        return new(x,y,width,height);
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState == WindowState.Minimized && HasTray)
            Dispatcher.InvokeAsync(() => { if (!closed && WindowState == WindowState.Minimized) HidePanel(); });
        if (WindowState == WindowState.Maximized) WindowState = WindowState.Normal;
        if (WindowState == WindowState.Normal) Dispatcher.InvokeAsync(() => FitPanel());
    }
}
