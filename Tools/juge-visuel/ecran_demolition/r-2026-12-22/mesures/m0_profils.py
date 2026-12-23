#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m0 — profil vertical : frontieres de rythme sur la reference (cadre 149) et les captures.
Chaque image ouverte imprime sa taille (preuve de lecture du bon fichier).
Controle positif : la largeur des trois images vaut 1080 (echelle X = 1,000).
"""
from PIL import Image
import sys

REF = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/reference-sites-1080x2102.png"
P = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
CAP24 = P + "E06_Dmolition_1080x2400.png"
CAP19 = P + "E06_Dmolition_1080x1920.png"


def med(vals):
    vals = sorted(vals)
    return vals[len(vals) // 2]


def profil(path, x0=40, x1=1040, seuil=4):
    im = Image.open(path).convert("RGB")
    w, h = im.size
    print(f"\n== {path.split('/')[-1]}  taille={w}x{h}")
    px = im.load()
    prev = None
    out = []
    for y in range(h):
        r = med([px[x, y][0] for x in range(x0, x1, 8)])
        g = med([px[x, y][1] for x in range(x0, x1, 8)])
        b = med([px[x, y][2] for x in range(x0, x1, 8)])
        cur = (r, g, b)
        if prev is None or max(abs(cur[i] - prev[i]) for i in range(3)) >= seuil:
            out.append((y, cur))
            prev = cur
    for y, c in out:
        print(f"  y={y:5d}  mediane_ligne={c}")
    return w, h


for p in (REF, CAP24, CAP19):
    profil(p)
