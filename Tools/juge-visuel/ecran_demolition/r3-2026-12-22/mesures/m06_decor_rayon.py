#!/usr/bin/env python3
# m06 — (a) le decor : est-il peint ou aplat ? ecart-type de luminance + comptage de contours.
#       (b) le rayon d'arrondi du coin haut-gauche d'une carte.
#       (c) le filet sous la tete.
# Controle positif : sur la REFERENCE le decor est un art peint -> ecart-type nettement > 0.
# Controle negatif : un aplat parfait donnerait 0,00.
from PIL import Image

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CIBLES = {
    "REF-SITES": f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "CAP-2400":  f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "E06-2400":  f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
}
def lum(p): return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

def decor(nom, x0, x1, y0, y1, etiq):
    im = Image.open(CIBLES[nom]).convert("RGB"); px = im.load()
    vals = [lum(px[x, y]) for y in range(y0, y1+1) for x in range(x0, x1+1)]
    n = len(vals); moy = sum(vals)/n
    sd = (sum((v-moy)**2 for v in vals)/n) ** .5
    # contours : |dL/dx| > 3 sur une rangee sur 8
    nc = 0; tot = 0
    for y in range(y0, y1+1, 8):
        for x in range(x0, x1):
            tot += 1
            if abs(lum(px[x+1, y]) - lum(px[x, y])) > 3: nc += 1
    print(f"   {nom:10s} {etiq:34s} x[{x0},{x1}] y[{y0},{y1}]  L moy={moy:6.2f}  ecart-type={sd:5.2f}  "
          f"contours={100*nc/tot:5.2f} % des pas")

def rayon(nom, xg, ytop, etiq, prof=40):
    """x du 1er pixel 'bord de carte' (plus clair que le fond) pour les rangees sous le sommet."""
    im = Image.open(CIBLES[nom]).convert("RGB"); px = im.load()
    print(f"   {nom:10s} {etiq}")
    prem = None
    for d in range(prof):
        y = ytop + d
        xs = [x for x in range(xg-10, xg+40) if lum(px[x, y]) > lum(px[xg-10, y]) + 6]
        if xs:
            if prem is None: prem = (d, xs[0])
            if d in (0, 1, 2, 4, 6, 8, 10, 12, 14, 16, 20):
                print(f"       +{d:2d} px : bord a x={xs[0]}")
    if prem: print(f"       1er bord : +{prem[0]} px, x={prem[1]}")

print("IMAGES :", {k: Image.open(v).size for k, v in CIBLES.items()})
print("\n== (a) decor ==")
decor("REF-SITES", 40, 1040, 240, 430, "decor sous la barre HUD")
decor("CAP-2400",  40, 1040, 280, 500, "decor (pas de HUD)")
decor("E06-2400",  40, 1040, 280, 500, "decor sous la barre HUD")
print("   -- temoin : un aplat connu (la bande basse) --")
decor("REF-SITES", 300, 900, 1760, 1790, "bande basse #141a21")
decor("CAP-2400",  300, 900, 2178, 2205, "bande basse")

print("\n== (b) rayon du coin haut-gauche de la carte 1 ==")
rayon("REF-SITES", 50, 1070, "carte 1, sommet y=1070")
rayon("CAP-2400",  46,  994, "carte 1, sommet y=994")

print("\n== (c) filet sous la tete ==")
for nom, ys in (("REF-SITES", range(600, 612)), ("CAP-2400", range(712, 726))):
    im = Image.open(CIBLES[nom]).convert("RGB"); px = im.load()
    print(f"   {nom}: " + "  ".join(f"y{y}={px[540, y]}" for y in ys))
