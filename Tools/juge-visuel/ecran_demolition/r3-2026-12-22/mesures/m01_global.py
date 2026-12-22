#!/usr/bin/env python3
# m01 — couche globale : taille, encre, luminance moyenne, palette quantifiee.
# Controle positif : la largeur des deux references et des deux captures vaut 1080 px (dossier).
# Controle negatif : la hauteur differe (2102 vs 2400 vs 1920) -> l'instrument doit le dire.
from PIL import Image
import os, sys

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
IMGS = [
    ("REF-79",      f"{BASE}/ecran_demolition/reference-1080x2102.png"),
    ("REF-SITES",   f"{BASE}/ecran_demolition/reference-sites-1080x2102.png"),
    ("CAP-2400",    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png"),
    ("CAP-1920",    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x1920.png"),
    ("E06-2400",    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png"),
    ("E06-1920",    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x1920.png"),
    ("E06-BAS-1920",f"{BASE}/passe-complete-2026-12-22/140-e06-dmolition-bas-1080x1920.png"),
    ("PLANCHE-030", f"{BASE}/passe-complete-2026-12-22/030-raser-un-site-1080x2400.png"),
]

def lum(p):
    return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

for name, path in IMGS:
    if not os.path.exists(path):
        print(f"{name:14s} ABSENT {path}")
        continue
    im = Image.open(path).convert("RGB")
    w, h = im.size
    px = list(im.getdata())
    n = len(px)
    # fond dominant : couleur la plus frequente apres quantification a 8 niveaux/canal
    hist = {}
    for p in px:
        k = (p[0] >> 5, p[1] >> 5, p[2] >> 5)
        hist[k] = hist.get(k, 0) + 1
    top = sorted(hist.items(), key=lambda kv: -kv[1])[:6]
    dom = top[0][0]
    encre = sum(c for k, c in hist.items() if k != dom)
    moy = sum(lum(p) for p in px) / n
    print(f"{name:14s} {w}x{h} px  n={n}")
    print(f"   luminance moyenne = {moy:6.2f}/255   encre (hors fond dominant) = {100*encre/n:6.3f} %")
    print(f"   palette (bins de 32) : " + "  ".join(
        f"({k[0]*32:3d},{k[1]*32:3d},{k[2]*32:3d}) {100*c/n:5.2f}%" for k, c in top))
