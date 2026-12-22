#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Repères horizontaux (bandes) de la référence et des captures.

Contrôle positif : la largeur des trois images est 1080 px et l'échelle X est 1,000
(300 CSS = 1080 px des deux côtés, dossier.md §Échelle).
Contrôle négatif : la hauteur diffère (2102 / 2400 / 1920) — la comparaison en Y se fait
par PARTIE, jamais en px absolus.
Sortie : pour chaque image, les frontières de luminance (changement de la médiane de ligne).
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image, ImageStat

IMGS = {
    "ref48": R + "ecran_appro/reference-1080x2102.png",
    "cap2400": R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png",
    "cap1920": R + "recapture-2026-12-22/E03_Chanedappro_1080x1920.png",
    "bas2400": R + "recapture-2026-12-22/E03_Chanedappro_bas_1080x2400.png",
    "bas1920": R + "recapture-2026-12-22/E03_Chanedappro_bas_1080x1920.png",
}


def med_row(im, y, x0=4, x1=1076):
    px = list(im.crop((x0, y, x1, y + 1)).convert("L").getdata())
    px.sort()
    return px[len(px) // 2]


def frontieres(path, seuil=6):
    im = Image.open(path).convert("RGB")
    w, h = im.size
    print(f"  {path.split('/')[-1]} : {w}x{h}")
    prev = med_row(im, 0)
    out = []
    for y in range(1, h):
        cur = med_row(im, y)
        if abs(cur - prev) >= seuil:
            out.append((y, prev, cur))
        prev = cur
    return im, out


for nom, p in IMGS.items():
    im, fr = frontieres(p)
    print(f"[{nom}] frontieres (y, L_avant, L_apres) :")
    for y, a, b in fr:
        print(f"    y={y:5d}  {a:3d} -> {b:3d}")
    st = ImageStat.Stat(im.convert("L"))
    print(f"    luminance moyenne = {st.mean[0]:.2f}")
    print()
