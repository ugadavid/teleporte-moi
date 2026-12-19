#requires -Version 7.4
# Sonde du Shell en lecture seule. La même identité reste vérifiable après le masquage.
param([long]$Handle)
$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class NotificationProbe {
    [StructLayout(LayoutKind.Sequential)]
    private struct Identifier {
        public int Size;
        public IntPtr Window;
        public uint Number;
        public Guid Guid;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }
    [DllImport("shell32.dll")]
    private static extern int Shell_NotifyIconGetRect(ref Identifier id, out Rect rect);
    public static string Read(IntPtr window, uint number) {
        var id = new Identifier { Size=Marshal.SizeOf<Identifier>(), Window=window, Number=number };
        Rect r;
        int hr = Shell_NotifyIconGetRect(ref id,out r);
        return hr < 0 ? "absente" : "présente " + (r.Right-r.Left) + " × " + (r.Bottom-r.Top);
    }
}
'@
if (!$Handle) {
    $app = @(Get-Process TeleporteMoi)
    if ($app.Count -ne 1 -or $app[0].MainWindowHandle -eq 0) { throw 'Ouvrir le panneau en premier' }
    $Handle = $app[0].MainWindowHandle.ToInt64()
}
"Renard · $([NotificationProbe]::Read($Handle,1))"
"Contrôle négatif · $([NotificationProbe]::Read($Handle,2))"
