"""Lecture des pages publiques du Setup TM-007 au premier plan sur la VM de recette."""
import ctypes as c
from ctypes import wintypes as w
from pathlib import Path
import sys
import time
from PIL import ImageGrab

user = c.WinDLL("user32")
user.SetProcessDpiAwarenessContext(c.c_void_p(-4))
user.GetForegroundWindow.restype = user.WindowFromPoint.restype = w.HWND
user.GetAncestor.restype = w.HWND
base = Path(__file__).resolve().parents[1] / 'artifacts' / 'TM-007'
page = sys.argv[1]
assert page in ('accueil','options','fin','progression')
window = w.HWND(user.GetForegroundWindow())
buf = c.create_unicode_buffer(256)
user.GetWindowTextW(window, buf, len(buf))
assert buf.value == "Installation de Téléporte-moi !", "Titre inattendu"
user.GetClassNameW(window, buf, len(buf))
assert buf.value == 'TWizardForm'
area = w.RECT()
assert user.GetClientRect(window, c.byref(area))
p = w.POINT()
assert user.ClientToScreen(window,c.byref(p))
def check():
    assert user.GetForegroundWindow() == window.value
    for i in range(10,area.right,30):
        for j in range(10,area.bottom,30):
            h = user.WindowFromPoint(w.POINT(p.x+i,p.y+j))
            assert user.GetAncestor(w.HWND(h),2) == window.value

check()
frame = ImageGrab.grab((p.x,p.y,p.x+area.right,p.y+area.bottom))
check()
frame.save(base / ('assistant-'+page+'.png'))
print(page, frame.size)
