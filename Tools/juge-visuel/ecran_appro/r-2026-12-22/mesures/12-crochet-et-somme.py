#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le « crochet » gris du coin haut-gauche (jeu) et la somme d'argent : se recouvrent-ils ?
Le crochet est GRIS (R≈G≈B), la somme est DORÉE (R>B+40) : deux détecteurs disjoints, donc
l'un ne peut pas compter l'autre.
Contrôle positif : dans la maquette, le détecteur « gris » ne doit trouver AUCUN objet de ce
genre dans la même zone (la somme y est dorée, l'étiquette ARGENT est blanc froid → on la
distingue par la forme : on borne la zone SOUS l'étiquette).
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
REF = f"{BASE}/ecran_appro/reference-1080x2102.png"
CAP = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png"

def gris(c):   return abs(c[0]-c[1]) <= 12 and abs(c[1]-c[2]) <= 12 and 60 < sum(c)//3 < 190
def dore(c):   return c[0] > 150 and c[0] - c[2] > 40

for nom, p, (x0, y0, x1, y1) in [("JEU", CAP, (0, 55, 300, 110)), ("MAQUETTE", REF, (0, 60, 300, 130))]:
    im = Image.open(p).convert("RGB"); px = im.load()
    g = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if gris(px[x, y])]
    d = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if dore(px[x, y])]
    print(f"=== {nom}  {os.path.basename(p)}  {im.size}   fenêtre {(x0,y0,x1,y1)}")
    if g:
        xs = [q[0] for q in g]; ys = [q[1] for q in g]
        print(f"   objet GRIS : {len(g)} px, bbox x {min(xs)}..{max(xs)}  y {min(ys)}..{max(ys)}")
    else:
        print("   objet GRIS : aucun")
    if d:
        xs = [q[0] for q in d]; ys = [q[1] for q in d]
        print(f"   somme DORÉE : {len(d)} px, bbox x {min(xs)}..{max(xs)}  y {min(ys)}..{max(ys)}")
        if g:
            gx = [q[0] for q in g]; gy = [q[1] for q in g]
            rx = (max(min(gx), min(xs)), min(max(gx), max(xs)))
            ry = (max(min(gy), min(ys)), min(max(gy), max(ys)))
            if rx[0] <= rx[1] and ry[0] <= ry[1]:
                print(f"   ⚠ RECOUVREMENT des deux bbox : x {rx[0]}..{rx[1]} ({rx[1]-rx[0]+1} px), "
                      f"y {ry[0]}..{ry[1]} ({ry[1]-ry[0]+1} px)")
            else:
                print("   pas de recouvrement des bbox")
