"""Sonde ponctuelle en lecture seule des témoins sur la VM mono-écran."""
import ctypes as c
import sys
import time
from ctypes import wintypes as w

user = c.WinDLL("user32")
dwm = c.WinDLL("dwmapi")
user.SetThreadDpiAwarenessContext(c.c_void_p(-4))
user.GetForegroundWindow.restype = w.HWND
user.MonitorFromWindow.restype = w.HMONITOR
user.MonitorFromPoint.restype = w.HMONITOR

class Placement(c.Structure):
    _fields_ = [("length", w.UINT), ("flags", w.UINT), ("state", w.UINT),
                ("minimum", w.POINT), ("maximum", w.POINT), ("normal", w.RECT)]

def box(r):
    return r.left, r.top, r.right - r.left, r.bottom - r.top

work = w.RECT()
assert user.SystemParametersInfoW(48, 0, c.byref(work), 0)
print("Zone", box(work))
seen = []
targets = {}

@c.WINFUNCTYPE(w.BOOL, w.HWND, w.LPARAM)
def check(handle, _):
    hwnd = w.HWND(handle)
    if not user.IsWindowVisible(hwnd):
        return True
    buf = c.create_unicode_buffer(80)
    user.GetWindowTextW(hwnd, buf, len(buf))
    name = buf.value
    if name == "Téléporte-moi !":
        print("Panneau actif", user.GetForegroundWindow() == handle)
        rect = w.RECT()
        if user.GetWindowRect(hwnd, c.byref(rect)):
            print("Panneau", "réduit" if user.IsIconic(hwnd) else box(rect),
                  "agrandi", bool(user.IsZoomed(hwnd)))
        targets["panneau"] = handle
        return True
    if name in ("TM004 Orion", "TM004 Lyre", "TM004 Duo"):
        alias = name.split()[1]
        if alias != "Duo":
            targets[alias] = handle
    elif name.startswith(("TM004-Notes","TM004a-Notes","TM006-Notes","TM007-Notes")) and "Bloc-notes" in name:
        alias = "Notes"
    elif name.startswith(("TM004-Dossier","TM006-Dossier","TM007-Dossier")):
        alias = "Dossier"
    else:
        return True
    v = w.RECT()
    p = Placement()
    p.length = c.sizeof(p)
    if user.GetWindowPlacement(hwnd, c.byref(p)):
        state = "réduite" if user.IsIconic(hwnd) else "max" if user.IsZoomed(hwnd) else "normal"
        visible = "-" if user.IsIconic(hwnd) or dwm.DwmGetWindowAttribute(hwnd,9,c.byref(v),c.sizeof(v)) else box(v)
        main = user.MonitorFromWindow(hwnd, 0) == user.MonitorFromPoint(w.POINT(0,0), 0)
        seen.append((alias,state,visible,box(p.normal),bool(p.flags & 2),main))
    return True

user.EnumWindows(check, 0)
if "--focus" in sys.argv:
    last = None
    start = time.monotonic()
    while time.monotonic() - start < 3:
        hwnd = user.GetForegroundWindow()
        name = c.create_unicode_buffer(40)
        user.GetWindowTextW(w.HWND(hwnd),name,len(name))
        value = next((alias for title,alias in (("Téléporte-moi !","panneau"),
            ("TM007-Notes","notes"),("TM007-Dossier","dossier")) if name.value.startswith(title)), "autre")
        if last != value:
            print(round(1000*(time.monotonic()-start)),value,flush=True)
            last = value
        time.sleep(0.01)
for label, state, visible, normal, maximized, main in sorted(seen):
    print(label, state, visible, "restauration Win32", normal, "vers max", maximized, "principal", main)

# Mesure optionnelle d'une série manuelle, limitée à une minute et aux deux témoins WPF.
if "--serie" in sys.argv and {"Orion", "Lyre", "panneau"} <= targets.keys():
    last = None
    for i in range(600):
        samples = []
        for alias in ("Orion", "Lyre"):
            hwnd = w.HWND(targets[alias])
            text = c.create_unicode_buffer(40)
            user.GetWindowTextW(hwnd, text, len(text))
            if text.value != "TM004 " + alias:
                sys.exit(0)
            rect = w.RECT()
            if dwm.DwmGetWindowAttribute(hwnd, 9, c.byref(rect), c.sizeof(rect)):
                sys.exit(1)
            samples.append(box(rect))
        if samples != last:
            print(i, samples, "focus", user.GetForegroundWindow() == targets["panneau"], flush=True)
            last = samples
        time.sleep(0.1)
