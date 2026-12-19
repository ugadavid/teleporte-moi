#requires -Version 7.4
param([Parameter(Mandatory)][string]$Build)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class ShellIcon {
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct FileInfo {
        public IntPtr Icon;
        public int Index;
        public uint Attributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=260)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=80)] public string Type;
    }
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfoW(string file, uint attributes, out FileInfo info, int size, uint flags);
    [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr icon);
    public static IntPtr Get(string file, int size) {
        FileInfo info;
        if(SHGetFileInfoW(file,0,out info,Marshal.SizeOf<FileInfo>(),size==16 ? 257u : 256u)==IntPtr.Zero)
            throw new InvalidOperationException("Icône Shell absente");
        return info.Icon;
    }
    public static bool Contains(byte[] pe,byte[] ico,int index) {
        int count = BitConverter.ToInt32(ico,14+index*16);
        int start = BitConverter.ToInt32(ico,18+index*16);
        return pe.AsSpan().IndexOf(ico.AsSpan(start,count))>=0;
    }
}
'@
$dir = Join-Path $env:LOCALAPPDATA 'Programs/TeleporteMoi'
$src = (Resolve-Path "$PSScriptRoot/../installer/Renard/Windows/TeleporteMoi.ico").Path
$ico = [IO.File]::ReadAllBytes($src)
$program = Join-Path $dir 'TeleporteMoi.exe'
$files = [ordered]@{
    Application = $program
    Setup = (Resolve-Path (Join-Path $Build 'TeleporteMoi Setup.exe')).Path
    Retrait = Join-Path $dir 'unins000.exe'
    Demarrer = Join-Path ([Environment]::GetFolderPath('Programs')) 'Téléporte-moi !.lnk'
    Bureau = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'Téléporte-moi !.lnk'
}
foreach($name in 'Application','Setup','Retrait') {
    $pe = [IO.File]::ReadAllBytes($files[$name])
    $count = @(0..9 | Where-Object { [ShellIcon]::Contains($pe,$ico,$_) }).Count
    "$name · $count/10 images ICO identiques dans le PE"
    if ($count -ne 10) { throw 'Icône incomplète' }
}
$sheet = [Drawing.Bitmap]::new(336,208)
$graphics = [Drawing.Graphics]::FromImage($sheet)
try {
    $x = 0
    foreach($path in @($src) + @($files.Values)){
        $path = (Resolve-Path -LiteralPath $path).Path
        "Lecture Shell $([IO.Path]::GetFileName($path))"
        foreach($size in 16,32){
            $handle = [ShellIcon]::Get($path,$size)
            try {
                $icon = [Drawing.Icon]::FromHandle($handle)
                foreach($y in 0,52){
                    $dy = $y + $(if($size -eq 32){104}else{0})
                    $brush = if ($y) { [Drawing.Brushes]::MidnightBlue } else { [Drawing.Brushes]::White }
                    $graphics.FillRectangle($brush,$x,$dy,56,52)
                    $graphics.DrawIcon($icon,$x+(56-$size)/2 ,$dy+(52-$size)/2)
                }
                $icon.Dispose()
            } finally { [void][ShellIcon]::DestroyIcon($handle) }
        }
        $x+=56
    }
    $sheet.Save((Join-Path $PSScriptRoot '../artifacts/TM-007/icones.png'),[Drawing.Imaging.ImageFormat]::Png)
} finally { $graphics.Dispose();$sheet.Dispose() }
