"""Comparer les pixels des deux rendus PNG sans modifier les images."""
from pathlib import Path
from PIL import Image, ImageChops
import sys

folder = Path(__file__).resolve().parents[1] / "artifacts" / "TM-004a" / "simulation" / "vues"
count, total, changed = 0, 0, 0
for name in sys.argv[1:]:
    with Image.open(folder / f"{name}-edge.png") as edge, Image.open(folder / f"{name}-wpf.png") as app:
        if edge.size != app.size:
            raise ValueError(f"{name} · {edge.size} ≠ {app.size}")
        diff = ImageChops.difference(edge.convert("RGB"), app.convert("RGB"))
        r, g, b = diff.split()
        delta = ImageChops.lighter(ImageChops.lighter(r, g), b)
        area = app.width * app.height
        n = area - delta.histogram()[0]
        if n:
            print(f"{name} · {n}/{area} différents · zone {diff.getbbox()} · max {delta.getextrema()[1]}")
        count += 1
        total += area
        changed += n
print(f"{count} paires · {changed} pixels différents sur {total}")
if not count or changed:
    sys.exit(1)
