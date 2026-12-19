"""Lecture des PNG natifs produits par le témoin. Aucune retouche."""
from pathlib import Path
from PIL import Image, ImageChops

folder = Path(__file__).resolve().parents[1] / "artifacts" / "TM-005"

def luminance(rgb):
    def linear(channel):
        c = channel/255
        return c/12.92 if c <= .04045 else ((c+.055)/1.055)**2.4
    return sum(a*linear(b) for a,b in zip((.2126,.7152,.0722),rgb))

def contrast(a,b):
    low,high = sorted((luminance(a),luminance(b)))
    return (high+.05)/(low+.05)

for amount in (0,17,34):
    dark,light = [Image.open(folder/f"fond-{amount}-{n}.png").convert("RGB") for n in ("noir","blanc")]
    assert dark.size == light.size == (688,643)
    assert dark.getpixel((0,0)) == (0,0,0) and light.getpixel((0,0)) == (255,255,255)
    a,b = [image.getpixel((310,160)) for image in (dark,light)]
    delta = [y-x for x,y in zip(a,b)]
    print(amount,a,b,delta,"contraste",round(contrast((235,244,255),b),2))
    assert all(abs(d-255*amount/100) <= 2 for d in delta)
    assert contrast((235,244,255),b) >= 4.5
    diff = ImageChops.difference(dark,light)
    # Toute la palette, y compris les rangées du bas après F2 puis Échap.
    # Un trou dans la surface de composition donnerait un écart de 255.
    interior = diff.crop((34,34,654,609))
    assert max(v for _,v in interior.getextrema()) <= 255*amount/100+2, interior.getextrema()
    # Le contour du renard est transparent. Vérifier la partie pleine, à une unité près.
    fox = diff.crop((41,36,73,68)).convert("L")
    assert sum(fox.histogram()[:2]) >= 512
    for box in [(47,84,397,136),(48,430,151,499),(55,198,219,293)]:
        assert diff.crop(box).getbbox() is None, box

for n in (34,35,40):
    rgb = tuple(round(v+(255-v)*n/100) for v in (27,36,49))
    print("Sombre sur blanc",n,round(contrast((235,244,255),rgb),2))
    assert (contrast((235,244,255),rgb)>=4.5) == (n==34)
print("Clair sur noir à 34 %",round(contrast((17,41,69),tuple(round(v*.66) for v in (243,247,252))),2))
