using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace TeleporteMoi;

internal sealed class NotificationIcon : IDisposable
{
    private const int Callback = 0x8001, Select = 0x400, KeyboardSelect = 0x401, ContextMenu = 0x7b;
    private const uint Add = 0, Modify = 1, Delete = 2, SetVersion = 4;
    private readonly uint taskbarCreated = RegisterWindowMessageW("TaskbarCreated");
    private readonly HwndSource source;
    private readonly Action<string> command;
    private IconData data;
    internal bool Available { get; private set; }

    internal NotificationIcon(HwndSource source, string status, Action<string> command)
    {
        this.source = source;
        this.command = command;
        data = new IconData {
            Size = Marshal.SizeOf<IconData>(), Owner = source.Handle, Id = 1,
            Flags = 1 | 2 | 4 | 0x80, // message, icône, infobulle standard
            Message = Callback, Tip = "Téléporte-moi ! · " + status, Version = 4
        };
        ExtractIconExW(Environment.ProcessPath!,0,0,out data.Icon,1);
        source.AddHook(Receive);
        Restore();
    }

    internal void Restore()
    {
        Available = data.Icon != 0 && (Shell_NotifyIconW(Modify,ref data) || Shell_NotifyIconW(Add,ref data));
        if (Available && !Shell_NotifyIconW(SetVersion,ref data))
        {
            Shell_NotifyIconW(Delete,ref data);
            Available = false;
        }
    }

    private nint Receive(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message == taskbarCreated && taskbarCreated != 0)
        {
            Restore();
            command("tray");
        }
        if (message != Callback) return 0;
        handled = true;
        switch ((int)lParam & 0xffff)
        {
            case Select:
            case KeyboardSelect:
                command("panel");
                break;
            case ContextMenu:
                Popup((short)wParam,(short)(wParam >> 16));
                break;
        }
        return 0;
    }

    internal void Popup(int x, int y)
    {
        var menu = CreatePopupMenu();
        if (menu == 0) { command("panel"); return; }
        try
        {
            AppendMenuW(menu,0,1,"&Ouvrir Téléporte-moi !");
            AppendMenuW(menu,0,2,"&Apparence");
            AppendMenuW(menu,0,3,"&Préférences");
            AppendMenuW(menu,0,4,"A&ide");
            AppendMenuW(menu,0x800,0,null);
            AppendMenuW(menu,0,5,"&Quitter");
            SetForegroundWindow(data.Owner);
            int selection = TrackPopupMenuEx(menu,0x102,x,y,data.Owner,0); // TPM_RETURNCMD | TPM_RIGHTBUTTON
            PostMessageW(data.Owner,0,0,0);
            if (selection is >= 1 and <= 5)
                command(selection switch { 2 => "prefs", 3 => "startup", 4 => "guide", 5 => "exit", _ => "panel" });
        }
        finally { DestroyMenu(menu); }
    }

    internal void Remove()
    {
        if (Available) Shell_NotifyIconW(Delete,ref data);
        Available = false;
    }

    public void Dispose()
    {
        source.RemoveHook(Receive);
        Remove();
        if (data.Icon != 0) DestroyIcon(data.Icon);
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct IconData
    {
        internal int Size;
        internal nint Owner;
        internal uint Id, Flags, Message;
        internal nint Icon;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] internal string Tip;
        internal uint State, Mask;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=256)] internal string Info;
        internal uint Version;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)] internal string Title;
        internal uint InfoFlags;
        internal Guid Guid;
        internal nint Balloon;
    }

    [DllImport("shell32.dll")] private static extern bool Shell_NotifyIconW(uint action,ref IconData data);
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)] private static extern uint ExtractIconExW(string file,int index,nint large,out nint small,uint count);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(nint icon);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern uint RegisterWindowMessageW(string name);
    [DllImport("user32.dll")] private static extern nint CreatePopupMenu();
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern bool AppendMenuW(nint menu,uint flags,nint id,string? caption);
    [DllImport("user32.dll")] private static extern int TrackPopupMenuEx(nint menu,uint flags,int x,int y,nint owner,nint options);
    [DllImport("user32.dll")] private static extern bool DestroyMenu(nint menu);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32.dll")] private static extern bool PostMessageW(nint hwnd,int message,nint w,nint l);
}
