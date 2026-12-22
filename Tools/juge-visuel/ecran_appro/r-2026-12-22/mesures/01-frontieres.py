#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Frontières horizontales : profil de luminance médiane par ligne, et sauts.
Contrôle positif : la largeur des 4 images est 1080 px (même échelle en X, ×3,6).
Contrôle négatif : la hauteur diffère (2102 / 2400 / 1920) — le script DOIT le dire.
Chaque mesure est donnée en px ET en % de la hauteur de l'image.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"
IMGS = {
    "REF48":  f"{BASE}/ecran_appro/reference-1080x2102.png",
    "REF154": f"{SCR}/cadre-154.png",
    "CAP2400": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png",
    "CAP1920": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png",
    "CAPBAS":  f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png",
}

def med(vs):
    vs = sorted(vs); n = len(vs)
    return vs[n // 2]

for nom, p in IMGS.items():
    im = Image.open(p).convert("L")
    w, h = im.size
    print(f"=== {nom}  {os.path.basename(p)}  {w}x{h}")
    px = im.load()
    prof = [med([px[x, y] for x in range(0, w, 4)]) for y in range(h)]
    # sauts de luminance médiane entre lignes consécutives
    sauts = []
    for y in range(1, h):
        d = prof[y] - prof[y - 1]
        if abs(d) >= 3:
            sauts.append((y, prof[y - 1], prof[y], d))
    # ne garder que les plus francs, groupés
    sauts.sort(key=lambda t: -abs(t[3]))
    gard = []
    for s in sauts:
        if all(abs(s[0] - g[0]) > 8 for g in gard):
            gard.append(s)
        if len(gard) >= 14:
            break
    for y, a, b, d in sorted(gard):
        print(f"   y={y:5d}  ({100*y/h:5.2f} % de la hauteur)  L {a:3d} -> {b:3d}  (Δ {d:+d})")
print("\nCONTRÔLE POSITIF : toutes les largeurs lues ci-dessus doivent valoir 1080.")
print("CONTRÔLE NÉGATIF : les hauteurs diffèrent (2102/2400/1920) — comparer en %.")
