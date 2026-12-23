#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""La plaque de titre (bandeau d'écran) et le cadre du geste : bornes et hauteurs.
Colonne x=12 : hors de tout texte, elle ne porte que les fonds. Un changement de couleur y
marque une frontière de zone.
Contrôle positif : la hauteur du CADRE du geste (EN COMMANDER) doit être proche réf/jeu — c'est
un composant de taille fixe. Contrôle négatif : la hauteur TOTALE de l'écran diffère (2102/2400).
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
IMS = {
    "REF48":   f"{BASE}/ecran_appro/reference-1080x2102.png",
    "CAP2400": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png",
    "CAP1920": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png",
}
for nom, p in IMS.items():
    im = Image.open(p).convert("RGB"); px = im.load(); w, h = im.size
    print(f"=== {nom}  {os.path.basename(p)}  {w}x{h}")
    col = [px[12, y] for y in range(h)]
    L = [sum(c)//3 for c in col]
    front = [y for y in range(1, h) if abs(L[y]-L[y-1]) >= 3]
    grp = []
    for y in front:
        if grp and y - grp[-1] <= 3: continue
        grp.append(y)
    for y in grp:
        print(f"   y={y:5d} ({100*y/h:5.2f} %)  {col[y-3]} -> {col[y+3]}")
    # cadre du geste : le rectangle doré de la bande basse
    # le TRAIT du cadre du geste vaut (90,74,42) : le détecteur « or » (R>110) ne le voyait pas
    # et attrapait du texte à la place (174 px puis 25 px au premier jet).
    def trait(c): return abs(c[0]-90) <= 10 and abs(c[1]-74) <= 12 and abs(c[2]-42) <= 10
    pts = [(x, y) for y in range(int(h*0.70), h) for x in range(30, 80) if trait(px[x, y])]
    if pts:
        ys = [q[1] for q in pts]; xs = [q[0] for q in pts]
        print(f"   montant GAUCHE du cadre du geste : x {min(xs)}..{max(xs)}  y {min(ys)}..{max(ys)}"
              f"  (hauteur {max(ys)-min(ys)+1} px)")
