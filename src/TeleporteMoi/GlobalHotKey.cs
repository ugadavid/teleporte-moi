using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace TeleporteMoi;

internal sealed class GlobalHotKey(HwndSource source, Action toggle) : IDisposable
{
    private const int Id = 1;
    private const int WmHotKey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModNoRepeat = 0x4000;
    private const uint VkToScan = 0;
    private const uint LeftOfOne = 0x29;
    private bool registered;
    internal string? Label { get; private set; }

    public string? Register(string[] args)
    {
        if (registered) return null;
        var shortcut = args switch
        {
            [] => "Alt+²",
            ["--raccourci", var value] => value,
            _ => null
        };
        if (shortcut is not { Length: 5 } || !shortcut.StartsWith("Alt+", StringComparison.OrdinalIgnoreCase)
            || (shortcut[4] != '²' && !char.IsAsciiLetter(shortcut[4])))
        {
            return $"Raccourci invalide « {shortcut ?? string.Join(" ", args)} ». " +
                   "Utilisez Alt+² ou associez Alt à une lettre de A à Z.";
        }

        Label = "Alt + " + char.ToUpperInvariant(shortcut[4]);
        // L’octet haut de VkKeyScanExW doit être nul (sans Maj, Ctrl ou AltGr).
        var layout = GetKeyboardLayout(0);
        int key = VkKeyScanExW(char.ToLowerInvariant(shortcut[4]), layout);
        if (key is <= 0 or > 255 || (shortcut[4] == '²' &&
            (key is 0x32 or 0x62 || MapVirtualKeyExW((uint)key, VkToScan, layout) != LeftOfOne)))
        {
            return $"La disposition de clavier actuelle ne permet pas {shortcut}.";
        }

        source.AddHook(Receive);
        registered = RegisterHotKey(source.Handle, Id, ModAlt | ModNoRepeat, (uint)key);
        if (registered) return null;

        var error = Marshal.GetLastWin32Error();
        source.RemoveHook(Receive);
        return error == 1409
            ? $"{shortcut} est déjà utilisé. Si l’atelier est déjà ouvert, son raccourci reste inchangé."
            : $"Windows n’a pas pu réserver {shortcut} (erreur {error}).";
    }

    private nint Receive(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (registered && message == WmHotKey && wParam == Id)
        {
            handled = true;
            toggle();
        }
        return 0;
    }

    public void Dispose()
    {
        if (!registered) return;
        registered = false;
        UnregisterHotKey(source.Handle, Id);
        source.RemoveHook(Receive);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(nint hwnd, int id, uint modifiers, uint key);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(nint hwnd, int id);

    [DllImport("user32.dll")]
    private static extern nint GetKeyboardLayout(uint threadId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern short VkKeyScanExW(char character, nint layout);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint MapVirtualKeyExW(uint code, uint mapType, nint layout);
}
