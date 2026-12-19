"""Vérification ponctuelle du clavier et de la disponibilité de Alt + ² sur la VM."""
import argparse
import ctypes as ct
import sys
from ctypes import wintypes as w

if not sys.stdout.isatty():
    sys.stdout.reconfigure(encoding="utf-8")

parser = argparse.ArgumentParser()
parser.add_argument("attendu", choices=["libre", "occupe"])
parser.add_argument("--touche", default="²", choices=["²", "Q"])
parser.add_argument("--conflit", action="store_true", help="réserver pendant 45 s au maximum sur le témoin")
args = parser.parse_args()

user = ct.WinDLL("user32", use_last_error=True)
user.GetKeyboardLayout.argtypes = [w.DWORD]
user.GetKeyboardLayout.restype = w.HANDLE
user.VkKeyScanExW.argtypes = [w.WCHAR, w.HANDLE]
user.VkKeyScanExW.restype = ct.c_short
user.MapVirtualKeyExW.argtypes = [w.UINT, w.UINT, w.HANDLE]
user.RegisterHotKey.argtypes = [w.HWND, ct.c_int, w.UINT, w.UINT]
user.UnregisterHotKey.argtypes = [w.HWND, ct.c_int]

layout = user.GetKeyboardLayout(0)
key = user.VkKeyScanExW(args.touche.lower(), layout)
if not 0 < key <= 255:
    raise SystemExit("Pas de touche directe sur la disposition courante")
scan = user.MapVirtualKeyExW(key, 0, layout)
print(f"Disposition 0x{layout & 0xFFFF:04X} · {args.touche} · VK 0x{key:02X} · scan 0x{scan:02X}")
if args.touche == "²" and (scan != 0x29 or key in (0x32, 0x62)):
    raise SystemExit("La touche ne correspond pas au ² à gauche du 1 sur AZERTY français")

# Un seul essai sur ce thread, sans boucle de messages ni acquisition de frappes.
if user.RegisterHotKey(None, 1, 0x4001, key):
    if args.conflit:
        import time
        print("Réservation de test",flush=True)
        time.sleep(45)
    if not user.UnregisterHotKey(None, 1):
        raise ct.WinError(ct.get_last_error())
    state = "libre"
else:
    error = ct.get_last_error()
    if error != 1409:  # ERROR_HOTKEY_ALREADY_REGISTERED
        raise ct.WinError(error)
    state = "occupe"
print(f"Alt+{args.touche} · {state}")
if state != args.attendu:
    raise SystemExit(f"État attendu · {args.attendu}")
