"""Témoin de composition. Mesure uniquement la fenêtre du banc sur nos propres aplats."""
import ctypes as c
from ctypes import wintypes as w
from pathlib import Path
import queue
import re
import sys
import threading
import time
import tkinter as tk
from PIL import ImageGrab

user = c.WinDLL("user32")
user.SetProcessDpiAwarenessContext(c.c_void_p(-4))
user.GetAncestor.restype = user.WindowFromPoint.restype = user.GetForegroundWindow.restype = w.HWND
dwm = c.WinDLL("dwmapi")
base = Path(__file__).resolve().parents[1] / "artifacts" / ("TM-007" if "--livraison" in sys.argv else "TM-005")
commands = queue.Queue()
window = tk.Tk()
window.title("TM005 · Témoin synthétique")
window.configure(bg="#6282a8")
window.geometry("1100x940+410+12")
if "--livraison" not in sys.argv:
    window.bind("<Button-1>", lambda e: print("fond-cliqué", flush=True))

def capture(pid, name):
    assert re.fullmatch(r"[a-z0-9-]+", name)
    # La fenêtre placée devant doit être celle du processus de recette et entièrement
    # entourée de notre témoin. Rejeter toute autre fenêtre intersectant le cadrage.
    panel = user.GetForegroundWindow()
    front = w.HWND(panel)
    proc = w.DWORD()
    user.GetWindowThreadProcessId(front, c.byref(proc))
    assert proc.value == pid, "panneau absent du premier plan"
    assert not user.IsIconic(front)
    owner = user.GetAncestor(w.HWND(window.winfo_id()), 2)
    def box(hwnd):
        r = w.RECT()
        assert user.GetWindowRect(w.HWND(hwnd), c.byref(r))
        return r.left, r.top, r.right, r.bottom
    x,y,r,b = box(panel)
    a,t,u,v = box(owner)
    assert a < x-16 and t < y-16 and r+16 < u and b+16 < v, "cadrage hors témoin"
    def safe():
        others = []
        reached = []
        @c.WINFUNCTYPE(w.BOOL,w.HWND,w.LPARAM)
        def check(handle, _):
            if handle == owner:
                reached.append(True)
                return False
            hwnd = w.HWND(handle)
            if handle == panel or not user.IsWindowVisible(hwnd) or user.IsIconic(hwnd):
                return True
            cloaked = w.DWORD()
            if not dwm.DwmGetWindowAttribute(hwnd,14,c.byref(cloaked),4) and cloaked.value:
                return True
            left,top,right,bottom = box(handle)
            if right > x-16 and left < r+16 and bottom > y-16 and top < b+16 and right>left and bottom>top:
                # Les deux calques du pointeur de recette couvrent l'écran entier.
                # Autoriser sur demande uniquement ces calques non interactifs
                # pour la simulation, jamais une fenêtre applicative.
                if ("--pointeur" in sys.argv and "--livraison" in sys.argv and
                        (left,top,right,bottom)==(0,0,1920,1080) and user.GetWindowLongW(hwnd,-20)==0x80800a8):
                    return True
                others.append(True)
            return True
        user.EnumWindows(check,0)
        return reached and not others and box(panel)==(x,y,r,b) and user.GetForegroundWindow()==panel
    assert safe(), "cadrage non isolé"
    picture = ImageGrab.grab((x-16,y-16,r+16,b+16),include_layered_windows=True)
    assert safe(), "cadrage modifié"
    picture.save(base / (name+".png"))
    def hit(dx,dy):
        return user.GetAncestor(w.HWND(user.WindowFromPoint(w.POINT(x+dx,y+dy))),2)
    if name != "avant":
        assert not user.IsZoomed(front)
        assert hit(0,0) == hit(r-x-1,b-y-1) == hit(-1,32) == owner
        assert hit((r-x)//2,40) == hit(r-x-42,36) == panel
    print(name,x,y,r-x,b-y,"zoom",user.IsZoomed(front),"coin libre",hit(0,0)==owner,flush=True)

def read():
    for line in sys.stdin:
        commands.put(line.strip().split())
    commands.put(["fin"])

def tick():
    if not commands.empty():
        cmd,*args = commands.get()
        if cmd=="fin":
            window.destroy()
            return
        if cmd=="fond":
            window.configure(bg=args[0])
            window.update_idletasks()
            print("ok",flush=True)
        if cmd=="photo":
            try:
                # Attendre la stabilisation après un changement de taille.
                for _ in range(8):
                    try:
                        capture(int(args[0]),args[1])
                        return window.after(25,tick)
                    except AssertionError:
                        time.sleep(.12)
                capture(int(args[0]),args[1])
            except Exception as error:
                print("refus",error,flush=True)
    window.after(25,tick)

threading.Thread(target=read,daemon=True).start()
window.after(350,lambda: print("prêt",flush=True))
window.after(400,tick)
window.mainloop()
