"""Comparer les PNG de la fenêtre complète et distinguer les écarts éditoriaux."""
from pathlib import Path
from PIL import Image, ImageChops

base = Path(__file__).resolve().parents[1] / 'artifacts' / 'TM-007'
for view in ['panneau-clair', 'panneau-sombre', 'presentation-clair', 'presentation-sombre',
             'raccourcis-clair', 'raccourcis-sombre', 'version', 'etroit']:
    left, right = [Image.open(base / f'{v}-{view}.png').convert('RGB') for v in ('tm006', 'alpha')]
    assert left.size == right.size, view
    diff = ImageChops.difference(left, right)
    r, g, b = diff.split()
    count = left.width * left.height - ImageChops.lighter(ImageChops.lighter(r,g),b).histogram()[0]
    print(view, left.size, count, diff.getbbox())
    # Seul le renard change dans le panneau. Les pages de l'aide changent aussi de texte.
    assert count > 0
    if view.startswith('panneau'):
        x,y,a,b = diff.getbbox()
        # L'ancienne tuile de 32 px avait une ombre de 5 px de part et d'autre.
        assert x >= 36 and y >= 33 and a <= 78 and b <= 75
    else:
        assert diff.crop((90,0,left.width,140 if view=='etroit' else 170)).getbbox() is None
        assert diff.crop((0,left.height-64,left.width,left.height)).getbbox() is None
