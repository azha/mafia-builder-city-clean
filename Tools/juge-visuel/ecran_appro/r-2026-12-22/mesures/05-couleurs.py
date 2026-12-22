#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Couleurs d'aplat : MÉDIANE d'une fenêtre 13×13, jamais un pixel, et jamais à moins de 3 px
d'un bord ni dans un texte.
Les points sont choisis APRÈS avoir borné chaque zone (cf. 06 et 10) : la bande basse de la
maquette va de y 1787 à 2057, son cadre de geste de 1938 à 2043 — un point pris à y 2000 tombe
DANS le cadre, pas dans la bande (erreur du premier jet, corrigée ici).
Contrôle positif : le papier du bon, token recopié → Δ attendu ≈ 0.
Contrôle négatif : le filet doré du jeu à y=141 contre le même point de la maquette → Δ ≫ 100.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"
IMs = {"ref48": f"{BASE}/ecran_appro/reference-1080x2102.png",
       "ref154": f"{SCR}/cadre-154.png",
       "cap": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png",
       "capbas": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png"}

def med(v):
    v = sorted(v); return v[len(v)//2]

def medcol(p, x, y, r=6):
    im = Image.open(p).convert("RGB"); px = im.load()
    f = lambda i: med([px[x+dx, y+dy][i] for dy in range(-r, r+1) for dx in range(-r, r+1)])
    return (f(0), f(1), f(2)), im.size

for k, v in IMs.items():
    print(f"{k:7s} = {os.path.basename(v)}  {Image.open(v).size}")
print()

PTS = [
    ("papier du bon (aplat)",           "ref48", (540, 700),  "cap", (540, 800)),
    ("fond d'écran sous le bon",        "ref48", (540, 1400), "cap", (540, 1500)),
    ("plaque de titre d'écran",         "ref48", (540, 445),  "cap", (540, 515)),
    ("fond de la bande basse",          "ref48", (20, 1900),  "cap", (20, 1950)),
    ("intérieur du cadre du geste",     "ref48", (540, 1990), "cap", (540, 2045)),
    ("trait du cadre du geste",         "ref48", (51, 1990),  "cap", (47, 2045)),
]
for lib, ia, pa, ib, pb in PTS:
    r = 1 if "trait" in lib else 6
    ca, _ = medcol(IMs[ia], *pa, r=r); cb, _ = medcol(IMs[ib], *pb, r=r)
    d = tuple(abs(x-y) for x, y in zip(ca, cb))
    print(f"{lib:32s} réf {str(ca):18s} jeu {str(cb):18s} Δ {str(d):12s} max {max(d)}")

print("\n— panneau « La chaîne » : maquette (cadre 154) vs jeu (planche « bas ») —")
paires = [
    ("fond de carte de maillon",  "ref154", (300, 1300), "capbas", (300, 1660)),
    ("point d'état (vert)",       "ref154", (101, 1352), "capbas", (106, 1709)),

]
for lib, ia, pa, ib, pb in paires:
    ca, _ = medcol(IMs[ia], *pa, r=4); cb, _ = medcol(IMs[ib], *pb, r=4)
    d = tuple(abs(x-y) for x, y in zip(ca, cb))
    print(f"{lib:32s} réf {str(ca):18s} jeu {str(cb):18s} Δ {str(d):12s} max {max(d)}")

print("\n— encre d'un nom de maillon : le pixel le PLUS clair d'une fenêtre sur un glyphe —")
for lib, ia, pa, ib, pb in [("nom du maillon", "ref154", (300, 1333), "capbas", (300, 1691))]:
    f = lambda k, pt: max([Image.open(IMs[k]).convert("RGB").load()[pt[0]+dx, pt[1]+dy]
                           for dy in range(-10, 11) for dx in range(-20, 21)], key=sum)
    ca, cb = f(ia, pa), f(ib, pb)
    print(f"   {lib:28s} réf {ca}  jeu {cb}  Δ {tuple(abs(x-y) for x,y in zip(ca,cb))}")

print("\nCONTRÔLE NÉGATIF — le filet doré du jeu à y=141 contre le même point de la maquette :")
a, _ = medcol(IMs["ref48"], 300, 141, r=1); b, _ = medcol(IMs["cap"], 300, 141, r=1)
print(f"   maquette {a}   jeu {b}   Δ {tuple(abs(x-y) for x,y in zip(a,b))}")
