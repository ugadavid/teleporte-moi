"""Comparer les PNG de la fenêtre complète et distinguer les écarts éditoriaux."""
from pathlib import Path
from PIL import Image, ImageChops

base = Path(__file__).resolve().parents[1] / 'artifacts' / 'TM-006'
for view in ['panneau-clair', 'panneau-sombre', 'presentation-clair', 'presentation-sombre',
             'raccourcis-clair', 'raccourcis-sombre', 'version', 'etroit']:
    left, right = [Image.open(base / f'{v}-{view}.png').convert('RGB') for v in ('tm005', 'alpha')]
    assert left.size == right.size, view
    diff = ImageChops.difference(left, right)
    r, g, b = diff.split()
    count = left.width * left.height - ImageChops.lighter(ImageChops.lighter(r,g),b).histogram()[0]
    print(view, left.size, count, diff.getbbox())
    if view.startswith('panneau'):
        assert count == 0
    else:
        assert count > 0
        # Le bandeau, les onglets et le pied doivent rester identiques.
        assert diff.crop((0, 0, left.width, 145 if view=='etroit' else 170)).getbbox() is None
        assert diff.crop((0, left.height-64, left.width, left.height)).getbbox() is None
