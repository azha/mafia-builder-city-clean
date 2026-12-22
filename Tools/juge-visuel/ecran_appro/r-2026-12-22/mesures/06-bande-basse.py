#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""La bande basse (voix du lieutenant + geste EN COMMANDER) : bornes, fond, cadre du geste.
On trouve les bornes par la colonne x=20 (hors de tout texte et de tout cadre) : la bande a un
fond propre. Puis on échantillonne la MÉDIANE à 3 px au moins de tout bord.
Contrôle positif : le papier du bon, mesuré par le même échantillonneur, donne Δ 0 (cf. 05).
Contrôle négatif : deux points pris DANS le même aplat doivent donner la même couleur.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
IMS = {
    "REF48":   f"{BASE}/ecran_appro/reference-1080x2102.png",
    "CAP2400": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png",
    "CAP1920": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png",
}

def med(v):
    v = sorted(v); return v[len(v)//2]

def mediane_fenetre(px, x, y, r=5):
    f = lambda i: med([px[x+dx, y+dy][i] for dy in range(-r, r+1) for dx in range(-r, r+1)])
    return (f(0), f(1), f(2))

for nom, p in IMS.items():
    im = Image.open(p).convert("RGB"); w, h = im.size; px = im.load()
    print(f"=== {nom}  {os.path.basename(p)}  {w}x{h}")
    col = [sum(px[20, y])//3 for y in range(h)]
    # bande basse : dernière rupture franche dans la moitié basse
    ruptures = [y for y in range(h//2, h) if abs(col[y]-col[y-1]) >= 4]
    print(f"  ruptures sur la colonne x=20 (moitié basse) : {ruptures}")
    for y in ruptures:
        print(f"    y={y:5d} ({100*y/h:5.2f} %)  L {col[y-1]:3d} -> {col[y]:3d}   "
              f"couleur au-dessus {mediane_fenetre(px, 20, max(0,y-12))}  "
              f"au-dessous {mediane_fenetre(px, 20, min(h-7, y+12))}")
print("""
CONTRÔLE NÉGATIF : deux fenêtres du MÊME aplat doivent donner la même couleur —
  REF48 bande basse x=20 y=1800 et x=1060 y=1800 :""")
im = Image.open(IMS["REF48"]).convert("RGB"); px = im.load()
print("   ", mediane_fenetre(px, 20, 1800), mediane_fenetre(px, 1060, 1800))
im = Image.open(IMS["CAP2400"]).convert("RGB"); px = im.load()
print("  CAP2400 x=20 y=1950 et x=1060 y=1950 :", mediane_fenetre(px, 20, 1950), mediane_fenetre(px, 1060, 1950))
