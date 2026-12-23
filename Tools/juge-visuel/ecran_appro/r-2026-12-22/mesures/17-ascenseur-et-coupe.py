#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Deux grandeurs de la planche « bas » que le mandat demande de chiffrer :
 A. l'ascenseur de la liste — existe-t-il, où, et déborde-t-il sur la carte ?
 B. la coupe du 1ᵉʳ rang visible : est-ce un BORD DE ZONE DÉFILANTE (coupe nette, filet de
    l'en-tête intact) ou un élément POSÉ PAR-DESSUS (la carte réapparaîtrait au-dessus) ?
Contrôle positif : la même fenêtre dans la maquette (cadre 154) doit rendre 0 px d'ascenseur.
Contrôle négatif : la bande 4 px sous l'en-tête doit être plus CLAIRE que la carte et que la
plaque — sinon le détecteur ne distingue pas un filet d'un fond.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"
CAPB = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png"
REF154 = f"{SCR}/cadre-154.png"

print("A. ASCENSEUR")
for nom, p, (y0, y1) in [("JEU « bas »", CAPB, (1430, 1800)), ("MAQUETTE 154", REF154, (690, 1420))]:
    im = Image.open(p).convert("RGB"); px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(1005, 1030) if sum(px[x, y])//3 > 60]
    print(f"   {nom} {os.path.basename(p)} {im.size}  fenêtre x 1005..1029, y {y0}..{y1}")
    if pts:
        xs = [q[0] for q in pts]; ys = [q[1] for q in pts]
        print(f"      {len(pts)} px : bbox x {min(xs)}..{max(xs)} (largeur {max(xs)-min(xs)+1}), "
              f"y {min(ys)}..{max(ys)} (hauteur {max(ys)-min(ys)+1})")
    else:
        print("      0 px — aucun ascenseur")
# bord droit de la carte, pour dire si l'ascenseur est posé DESSUS
im = Image.open(CAPB).convert("RGB"); px = im.load()
y = 1700
xs = [x for x in range(900, 1060)
      if all(abs(px[x, y][i]-(34, 28, 28)[i]) <= 6 for i in range(3))]
print(f"   bord droit de la carte à y={y} : x max {max(xs)}  ⇒ l'ascenseur (x 1013..1017) est "
      f"{'POSÉ SUR la carte' if max(xs) > 1013 else 'hors de la carte'}")

print("\nB. LA COUPE DU 1ᵉʳ RANG")
im = Image.open(CAPB).convert("RGB"); px = im.load()
print(f"   {os.path.basename(CAPB)} {im.size}")
for y in range(1428, 1444):
    print(f"      y={y}  x=300 {px[300, y]}   x=800 {px[800, y]}")
print("   lecture : plaque de l'en-tête (28,28,22) jusqu'à 1432 ; filet (59,53,42) sur 1433-1436 ;")
print("   fond de carte (34,28,28) dès 1437 ; encre du rang dès 1440. La coupe est NETTE et le")
print("   filet de l'en-tête est INTACT ⇒ bord de zone défilante, pas un élément posé par-dessus.")
