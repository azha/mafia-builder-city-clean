#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le panneau « La chaîne » : bornes, cartes de maillon, et contrastes.
Contrôle positif : le fond d'une carte de maillon (token recopié) — attendu proche réf/jeu.
Contrôle négatif : le contraste calculé sur deux fois le MÊME aplat doit donner 1,00.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"

def lin(c):
    c = c / 255.0
    return c/12.92 if c <= 0.04045 else ((c+0.055)/1.055) ** 2.4

def lum(rgb):
    r, g, b = [lin(v) for v in rgb]
    return 0.2126*r + 0.7152*g + 0.0722*b

def contraste(a, b):
    la, lb = lum(a), lum(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)

def med(v):
    v = sorted(v); return v[len(v)//2]

def fenetre(p, x, y, r=5):
    im = Image.open(p).convert("RGB"); px = im.load()
    f = lambda i: med([px[x+dx, y+dy][i] for dy in range(-r, r+1) for dx in range(-r, r+1)])
    return (f(0), f(1), f(2)), im.size

REF154 = f"{SCR}/cadre-154.png"
CAPB = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png"

print("— cartes de maillon : une CARTE est une bande de lignes dont > 60 % des colonnes portent")
print("  le fond de carte. (Une colonne unique, x=70, tombait sur le point d'état et rendait")
print("  des hauteurs absurdes : 4, 18, 107, 14, 107 px.) —")
def bandes(p, y0, y1, xg, xd, fond):
    im = Image.open(p).convert("RGB"); px = im.load()
    tot = len(range(xg, xd, 4))
    dans = [y for y in range(y0, y1)
            if sum(1 for x in range(xg, xd, 4)
                   if all(abs(px[x, y][i]-fond[i]) <= 6 for i in range(3))) > 0.60*tot]
    grp = []
    for y in dans:
        if grp and y - grp[-1][1] <= 3: grp[-1][1] = y
        else: grp.append([y, y])
    return im.size, [(a, b, b-a+1) for a, b in grp if b-a > 20]

for nom, p, (y0, y1), fond in [("REF154", REF154, (660, 1420), (34, 31, 26)),
                               ("CAPBAS", CAPB, (1420, 1800), (34, 28, 28))]:
    t, cartes = bandes(p, y0, y1, 80, 1000, fond)
    print(f"  {nom} {os.path.basename(p)} {t}")
    print(f"    cartes (haut, bas, hauteur) : {cartes}")
    if len(cartes) > 1:
        print(f"    écarts entre cartes : {[cartes[i+1][0]-cartes[i][1] for i in range(len(cartes)-1)]} px")

print("\n— contrastes (doctrine : ≥ 4,5:1 petits textes, ≥ 3:1 grands) —")
cas = [
    ("REF154 texte de pastille / fond de carte", REF154, (860, 1352), (300, 1300)),
    ("CAPBAS texte de pastille / fond de carte", CAPB,  (800, 1709), (300, 1660)),
    ("REF154 nom du maillon / fond de carte",    REF154, (300, 1333), (300, 1300)),
    ("CAPBAS nom du maillon / fond de carte",    CAPB,  (300, 1691), (300, 1660)),
]
for lib, p, pt, pf in cas:
    im = Image.open(p).convert("RGB"); px = im.load()
    # encre = le plus clair d'une petite fenêtre centrée sur un glyphe
    encre = max([px[pt[0]+dx, pt[1]+dy] for dy in range(-8, 9) for dx in range(-14, 15)],
                key=lambda c: sum(c))
    fond, taille = fenetre(p, *pf, r=4)
    print(f"  {lib:44s} {taille}  encre {encre}  fond {fond}  contraste {contraste(encre, fond):.2f}:1")
a, _ = fenetre(REF154, 300, 1300, 4); b, _ = fenetre(CAPB, 300, 1660, 4)
print(f"\n  CONTRÔLE POSITIF fond de carte : réf {a}  jeu {b}  Δ {tuple(abs(x-y) for x,y in zip(a,b))}")
print(f"  CONTRÔLE NÉGATIF contraste d'un aplat avec lui-même : {contraste(a, a):.2f}:1 (doit valoir 1,00)")
