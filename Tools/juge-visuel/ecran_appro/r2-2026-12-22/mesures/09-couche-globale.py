#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Couche globale : palette quantifiée, luminance moyenne, densité d'encre, fond de page.

La référence fait 2102 px de haut et les captures 2400/1920 : les parts d'aire ne sont PAS
comparables telles quelles (le gabarit n'a pas la même hauteur, et la capture porte en plus la
barre d'onglets du client). On compare donc aussi la BANDE UTILE (du haut du bandeau de titre
au bas de la bande basse), ramenée en %.

Fond de page : le dossier liste comme ASSUMÉ un décor « aplat #0d0d0d au lieu du dégradé chaud
#1c1a17 → #151310 → #111014 ». On vérifie ici si c'est encore vrai.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

def temoins():
    """Dossier des témoins rendus (cadre-154.png, cadre-159.png) : 1er argument, ou $TEMOINS.
    Les rendre avec, depuis une COPIE de la page (cf. mesures/00-provenance.md) :
        python3 Tools/rendre-tel.py <copie>/ecrans-brennar-6.html 154 <dir>/cadre-154.png 3.6"""
    d = sys.argv[1] if len(sys.argv) > 1 else os.environ.get("TEMOINS", "")
    if not d or not os.path.isdir(d):
        print("usage : " + os.path.basename(__file__) + " <dossier-des-temoins>   (ou TEMOINS=…)")
        sys.exit(2)
    return d.rstrip("/") + "/"


S = temoins()


CAS = (
    ("REF cadre48", R + "ecran_appro/reference-1080x2102.png", 434, 2102),
    ("MAQ cadre154", S + "cadre-154.png", 434, 2102),
    ("CAPTURE 2400", R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png", 504, 2152),
    ("CAPTURE 1920", R + "recapture-2026-12-22/E03_Chanedappro_1080x1920.png", 403, 1672),
)


def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    return tuple(sorted(c[k] for c in px)[len(px) // 2] for k in range(3))


for nom, path, y0, y1 in CAS:
    im = Image.open(path).convert("RGB")
    w, h = im.size
    print(f"=== {nom} : {path.split('/')[-1]} {im.size}  (bande utile y {y0}..{y1}) ===")
    z = im.crop((0, y0, w, y1))
    g = z.convert("L")
    n = z.width * z.height
    print(f"  luminance moyenne de la bande utile = {sum(g.getdata())/n:.2f}")
    print(f"  densité d'encre (part des px L>60) = {100.0*sum(1 for v in g.getdata() if v > 60)/n:.1f} %")
    q = z.quantize(colors=6, method=Image.MEDIANCUT).convert("RGB")
    hist = {}
    for p in q.getdata():
        hist[p] = hist.get(p, 0) + 1
    print("  palette (6 couleurs, part de l'aire) :")
    for c, k in sorted(hist.items(), key=lambda t: -t[1]):
        print(f"      {c}  {100.0*k/n:5.1f} %")
    print("  fond de page (colonne x=10..30, hors contenu) à 3 hauteurs :")
    for frac in (0.1, 0.5, 0.9):
        y = int(y0 + frac * (y1 - y0))
        print(f"      y={y} : {med(im, 8, y, 32, y + 10)}")
    print()
