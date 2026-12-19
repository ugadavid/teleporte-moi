using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace TeleporteMoi;

// Surface Win32 de l'inventaire. Aucune opération sur l'état des fenêtres.
internal static class Native
{
    internal const uint QueryLimitedInformation = 0x1000;

    [StructLayout(LayoutKind.Sequential)]
    internal struct Bounds
    {
        public int Left, Top, Right, Bottom;
        internal readonly bool Valid => Right > Left && Bottom > Top;
        internal readonly RectPx Pixels => new(Left, Top, Right - Left, Bottom - Top);
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct MonitorInfo
    {
        public int Size;
        public Bounds Full, Work;
        public int Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct DisplayDevice
    {
        public int Size;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
        public int Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
    }

    [ComImport, Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A")]
    internal class VirtualDesktopManager { }

    [ComImport, Guid("A5CD92FF-29BE-454C-8D04-D82879FB3F1B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IVirtualDesktopManager
    {
        [PreserveSig] int IsWindowOnCurrentVirtualDesktop(nint hwnd, [MarshalAs(UnmanagedType.Bool)] out bool current);
    }

    internal delegate bool MonitorCallback(nint monitor, nint dc, nint rect, nint data);
    internal delegate bool WindowCallback(nint hwnd, nint data);

    private const string User = "user32.dll";
    [StructLayout(LayoutKind.Sequential)]
    private struct LastInput { public int Size, Tick; }
    [DllImport(User)] private static extern bool GetLastInputInfo(ref LastInput input);
    internal static int? InputTick()
    {
        var input = new LastInput { Size = Marshal.SizeOf<LastInput>() };
        return GetLastInputInfo(ref input) ? input.Tick : null;
    }
    [DllImport(User)] internal static extern nint GetForegroundWindow();
    [DllImport(User)] internal static extern nint GetShellWindow();
    [DllImport(User)] internal static extern nint GetWindow(nint hwnd, uint command);
    [DllImport(User)] internal static extern uint GetWindowThreadProcessId(nint hwnd, out uint pid);
    [DllImport(User)] internal static extern bool EnumWindows(WindowCallback callback, nint data);
    [DllImport(User)] internal static extern bool IsIconic(nint hwnd);
    [DllImport(User)] internal static extern bool IsZoomed(nint hwnd);
    [DllImport(User)] internal static extern bool IsWindowVisible(nint hwnd);
    [DllImport(User)] internal static extern bool GetWindowRect(nint hwnd, out Bounds box);
    [DllImport(User)] internal static extern uint GetWindowLongW(nint hwnd, int index);
    [DllImport(User)] internal static extern nint MonitorFromWindow(nint hwnd, uint flags);
    [DllImport(User, CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int GetWindowTextW(nint hwnd, StringBuilder text, int length);
    [DllImport(User, CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int GetClassNameW(nint hwnd, StringBuilder text, int length);
    [DllImport(User)] internal static extern bool EnumDisplayMonitors(nint dc, nint clip, MonitorCallback callback, nint data);
    [DllImport(User, CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern bool GetMonitorInfoW(nint monitor, ref MonitorInfo info);
    [DllImport(User, CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern bool EnumDisplayDevicesW(string? device, uint index, ref DisplayDevice info, uint flags);
    [DllImport("shcore.dll")]
    internal static extern int GetDpiForMonitor(nint monitor, int type, out uint x, out uint y);
    [DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
    internal static extern int ReadCloaked(nint hwnd, int attribute, out int value, int size);
    [DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
    internal static extern int ReadFrame(nint hwnd, int attribute, out Bounds value, int size);
    [DllImport("kernel32.dll")]
    internal static extern SafeProcessHandle OpenProcess(uint access, bool inherit, uint pid);
    [DllImport("kernel32.dll")]
    internal static extern bool GetProcessTimes(SafeProcessHandle process, out long started, out long ended,
        out long kernel, out long user);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern bool QueryFullProcessImageNameW(SafeProcessHandle process, uint flags, StringBuilder name, ref int length);
}
