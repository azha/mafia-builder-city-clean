#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Combien d'encre y a-t-il entre le bas du bon et le haut de la bande, sur chaque planche ?
« Encre » = pixel qui s'écarte de plus de 12/255 de la médiane de SA ligne (le décor est un
dégradé : comparer à la ligne, pas à une constante).
Contrôle positif : la même mesure sur la bande du BON (y 737-1226) doit renvoyer beaucoup
d'encre sur les trois planches — l'instrument voit donc bien de l'encre quand il y en a.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
def med(v):
    v = sorted(v); return v[len(v)//2]

def encre(p, y0, y1):
    im = Image.open(p).convert("L"); px = im.load(); w, h = im.size
    n = 0
    for y in range(y0, y1):
        ref = med([px[x, y] for x in range(0, w, 7)])
        n += sum(1 for x in range(w) if abs(px[x, y]-ref) > 12)
    return im.size, n, (y1-y0)*w

CAS = [
    ("CAP2400 — entre le bon et la bande", "E03_Chanedappro_1080x2400.png", 1232, 1855),
    ("CAPBAS  — entre le bon et la bande", "E03_Chanedappro_bas_1080x2400.png", 1232, 1855),
    ("CAP1920 — entre le bon et la bande", "E03_Chanedappro_1080x1920.png", 1125, 1374),
    ("CAP2400 — le bon (contrôle positif)", "E03_Chanedappro_1080x2400.png", 737, 1226),
    ("CAP1920 — le bon (contrôle positif)", "E03_Chanedappro_1080x1920.png", 635, 1119),
]
for lib, f, y0, y1 in CAS:
    t, n, tot = encre(f"{BASE}/planches-client2-2026-12-22/{f}", y0, y1)
    print(f"{lib:38s} {t}  y {y0}..{y1}  encre {n:7d} px / {tot} ({100*n/tot:5.2f} %)")
