#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Textes : bbox d'encre RÉELLE et hauteur de capitale, réf vs jeu, à la même échelle X (×3,6).
Encre claire sur fond sombre : pixel > fond médian + 40. On donne la bbox, la largeur et la
hauteur ; pour un mot tout en capitales sans accent ni apostrophe, la hauteur EST la hauteur de
capitale.
Contrôle positif : « BON DE COMMANDE » (même mot, même rôle, même casse) — attendu proche.
Contrôle négatif : « ARGENT » porte un interlettrage dans la maquette — il DOIT sortir plus large.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"

def med(v):
    v = sorted(v); return v[len(v)//2]

def bbox_clair(p, x0, y0, x1, y1, marge=40):
    im = Image.open(p).convert("L"); px = im.load()
    fond = med([px[x, y] for y in range(y0, y1) for x in range(x0, x1)])
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if px[x, y] > fond + marge]
    if not pts: return im.size, fond, None
    xs = [q[0] for q in pts]; ys = [q[1] for q in pts]
    return im.size, fond, (min(xs), min(ys), max(xs), max(ys))

def bbox_sombre(p, x0, y0, x1, y1, marge=60):
    im = Image.open(p).convert("L"); px = im.load()
    fond = med([px[x, y] for y in range(y0, y1) for x in range(x0, x1)])
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if px[x, y] < fond - marge]
    if not pts: return im.size, fond, None
    xs = [q[0] for q in pts]; ys = [q[1] for q in pts]
    return im.size, fond, (min(xs), min(ys), max(xs), max(ys))

REF = f"{BASE}/ecran_appro/reference-1080x2102.png"
REF154 = f"{SCR}/cadre-154.png"
CAP = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png"
CAPB = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png"

CAS = [
    # (libellé, fonction, (réf, fenêtre réf), (jeu, fenêtre jeu))
    ("ARGENT (étiquette HUD)",        bbox_clair, (REF, (40, 35, 300, 70)),    (CAP, (30, 20, 300, 55))),
    ("BON DE COMMANDE",               bbox_sombre,(REF, (660, 688, 1000, 718)),(CAP, (620, 770, 1000, 810))),
    ("titre « Commander de la… »",    bbox_clair, (REF, (40, 450, 1000, 525)), (CAP, (40, 530, 1000, 610))),
    ("sous-titre « Sans elle… »",     bbox_clair, (REF, (40, 530, 1000, 575)), (CAP, (40, 610, 1000, 650))),
    ("EN COMMANDER (geste)",          bbox_clair, (REF, (80, 1960, 520, 2020)),(CAP, (80, 2020, 520, 2080))),
    ("ça part du compte tout de suite",bbox_clair,(REF, (600, 1965, 1000, 2015)),(CAP,(600, 2025, 1010, 2075))),
    ("« La chaîne » (titre panneau)", bbox_clair, (REF154, (40, 460, 700, 530)), (CAPB, (90, 1295, 700, 1370))),
    ("sous-titre « Chaque maillon… »",bbox_clair, (REF154, (40, 535, 900, 570)), (CAPB, (90, 1375, 950, 1412))),
]
for lib, fn, (pa, fa), (pb, fb) in CAS:
    ta, fonda, ba = fn(pa, *fa)
    tb, fondb, bb = fn(pb, *fb)
    la = (ba[2]-ba[0]+1, ba[3]-ba[1]+1) if ba else None
    lb = (bb[2]-bb[0]+1, bb[3]-bb[1]+1) if bb else None
    print(f"{lib}")
    print(f"   réf {os.path.basename(pa)} {ta} fond L={fonda}  bbox {ba}  (l×h {la})")
    print(f"   jeu {os.path.basename(pb)} {tb} fond L={fondb}  bbox {bb}  (l×h {lb})")
    if la and lb:
        print(f"   Δ largeur {lb[0]-la[0]:+d} px ({100*(lb[0]-la[0])/la[0]:+.1f} %)   "
              f"Δ hauteur {lb[1]-la[1]:+d} px ({100*(lb[1]-la[1])/la[1]:+.1f} %)")
