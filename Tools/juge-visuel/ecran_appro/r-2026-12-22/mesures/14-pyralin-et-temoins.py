#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Témoins à CHAÎNE IDENTIQUE : le même mot des deux côtés, donc largeur et hauteur comparables
sans hypothèse. « Pyralin » et « pour le brindle » viennent du cadre 48 ; « il vous prend encore
au sérieux » du cadre 49 (le cadre 48 porte « il vous fait attendre exprès » : mauvais témoin).
Encre sombre sur papier clair : pixel < fond − 60.
Contrôle positif : « pour le brindle » (même chaîne, même rang) — on attend un écart faible.
Contrôle négatif : « Pyralin » — on sait déjà, à l'œil, que la forme des lettres change.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"

def med(v):
    v = sorted(v); return v[len(v)//2]

def bbox(p, x0, y0, x1, y1):
    im = Image.open(p).convert("L"); px = im.load()
    fond = med([px[x, y] for y in range(y0, y1) for x in range(x0, x1)])
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if px[x, y] < fond - 60]
    if not pts: return im.size, None
    xs = [q[0] for q in pts]; ys = [q[1] for q in pts]
    return im.size, (min(xs), min(ys), max(xs), max(ys), len(pts))

REF48 = f"{BASE}/ecran_appro/reference-1080x2102.png"
REF49 = f"{SCR}/cadre-49.png"
CAP = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png"

CAS = [
    ("« Pyralin »",                       (REF48, (85, 672, 420, 728)),  (CAP, (95, 772, 430, 842))),
    ("« pour le brindle »",               (REF48, (700, 762, 1000, 806)),(CAP, (660, 872, 1000, 922))),
    ("« il vous prend encore au sérieux »",(REF49, (440, 968, 1000, 1012)),(CAP, (350, 1130, 1000, 1180))),
    ("« BON DE COMMANDE »",               (REF48, (690, 686, 1000, 716)), (CAP, (650, 772, 1000, 806))),
]
for lib, (pa, fa), (pb, fb) in CAS:
    ta, ba = bbox(pa, *fa); tb, bb = bbox(pb, *fb)
    print(f"{lib}")
    print(f"   maquette {os.path.basename(pa)} {ta}  bbox {ba}")
    print(f"   jeu      {os.path.basename(pb)} {tb}  bbox {bb}")
    if ba and bb:
        la = (ba[2]-ba[0]+1, ba[3]-ba[1]+1); lb = (bb[2]-bb[0]+1, bb[3]-bb[1]+1)
        print(f"   largeur {la[0]} → {lb[0]} px ({100*(lb[0]-la[0])/la[0]:+.1f} %)   "
              f"hauteur {la[1]} → {lb[1]} px ({100*(lb[1]-la[1])/la[1]:+.1f} %)   "
              f"densité d'encre {ba[4]} → {bb[4]} px ({100*(bb[4]-ba[4])/ba[4]:+.1f} %)")
