"""Capture du seul menu du banc --discret sous Windows à 100 %."""
import ctypes as c
from ctypes import wintypes as w
from pathlib import Path
from PIL import ImageGrab

user = c.WinDLL("user32")
user.SetProcessDpiAwarenessContext(c.c_void_p(-4))
user.GetForegroundWindow.restype = user.WindowFromPoint.restype = w.HWND
front = w.HWND(user.GetForegroundWindow())
buf = c.create_unicode_buffer(256)
user.GetWindowTextW(front, buf, len(buf))
assert buf.value == "Téléporte-moi !"
p = w.POINT(125,95)
assert user.ClientToScreen(front,c.byref(p))
menu = w.HWND(user.WindowFromPoint(p))
user.GetClassNameW(menu,buf,len(buf))
assert buf.value == "#32768"
owner = w.DWORD()
panel = w.DWORD()
user.GetWindowThreadProcessId(menu,c.byref(owner))
user.GetWindowThreadProcessId(front,c.byref(panel))
assert owner.value == panel.value
r = w.RECT()
assert user.GetWindowRect(menu,c.byref(r))
assert (r.right-r.left,r.bottom-r.top) == (215,125)
frame = ImageGrab.grab((r.left,r.top,r.right,r.bottom))
assert user.GetForegroundWindow() == front.value and user.WindowFromPoint(p) == menu.value
frame.save(Path(__file__).resolve().parents[1] / "artifacts" / "TM-007" / "menu.png")
