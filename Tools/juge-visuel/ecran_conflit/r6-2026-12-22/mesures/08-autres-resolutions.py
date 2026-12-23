#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""08 — Autres résolutions : rien de coupé hors défilé, rien hors cadre, proportions conservées.

Contrôle POSITIF : la largeur des cartes, en % de la largeur d'écran, doit être la MÊME aux
                   trois captures (le reflux ne touche pas X).
Contrôle NÉGATIF : à 1920 non défilé, le compte de cartes entières doit être < 4 ; s'il vaut 4
                   comme à 1920 défilé, l'instrument ne voit pas la coupe.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 08 — autres résolutions ===")


def cartes(im, y0, y1):
    px = im.load()
    fond, _ = mediane(im, 10, (y0 + y1) // 2 - 12, 34, (y0 + y1) // 2 + 12)
    seuil = sum(fond) / 3 + 18
    runs = []; d = None
    for y in range(y0, y1):
        v = max(sum(px[x, y]) / 3 for x in range(46, 58))
        if v > seuil and d is None:
            d = y
        elif v <= seuil and d is not None:
            if y - d >= 40:
                runs.append((d, y - 1))
            d = None
    if d is not None and y1 - d >= 40:
        runs.append((d, y1 - 1))
    return runs


def frontiere_bandeau(im, depart):
    px = im.load()
    for y in range(depart, im.size[1] - 3):
        c = px[20, y]
        if c[2] - c[0] >= 5:
            return y
    return None


for nom, ch, y0 in (("CAP 1080x2400", CAP24, 950), ("CAP 1920 (arrivée)", CAP19, 850),
                    ("CAP 1920 (défilé)", CAP19B, 600)):
    im = ouvrir(ch)
    fr = frontiere_bandeau(im, int(im.size[1] * 0.60))
    rs = cartes(im, y0, fr)
    print(f"\n-- {nom} --  frontière du bandeau bas y={fr}")
    print(f"   cartes détectées au-dessus du bandeau : {len(rs)}  {rs}")
    for i, (a, b) in enumerate(rs):
        h = b - a + 1
        etat = " ⚠ TRONQUÉE au pli de défilement" if h < 160 else " entière"
        print(f"      carte {i+1}: y {a}..{b}  hauteur={h} px{etat}")
    entieres = sum(1 for a, b in rs if b - a + 1 >= 160)
    print(f"   ⇒ cartes ENTIÈRES : {entieres} / 4   (tronquées : {len(rs)-entieres}, "
          f"non rendues : {4-len(rs)})")
    # largeur des cartes en % de l'écran
    if rs:
        a, b = rs[0]
        px = im.load()
        fond, _ = mediane(im, 10, (a + b) // 2 - 10, 34, (a + b) // 2 + 10)
        s = sum(fond) / 3 + 18
        # x < 1060 : au-delà se trouve la BARRE DE DÉFILEMENT, qu'une mesure naïve
        # prend pour le bord de la carte (elle donnait 1029 px = 95,3 %).
        xs = [x for x in range(0, 1060) if sum(px[x, (a + b) // 2]) / 3 > s]
        print(f"   contrôle positif — carte 1 : x {min(xs)}..{max(xs)}  largeur="
              f"{max(xs)-min(xs)+1} px = {100.0*(max(xs)-min(xs)+1)/1080:.1f} % de l'écran")

print("\n-- barre d'onglets du bas (présente ? déborde-t-elle ?) --")
for nom, ch in (("CAP 1080x2400", CAP24), ("CAP 1920 (arrivée)", CAP19)):
    im = ouvrir(ch); px = im.load()
    H = im.size[1]
    # encre claire dans les 180 dernières lignes
    bb, n = encre_bbox(im, 0, H - 180, 1080, H, lambda c: sum(c) / 3 > 95)
    print(f"   {nom}: encre de la barre bbox={bb}  n={n}  (bas de l'image y={H-1})")

print("\n-- indicateur de défilement (colonne de droite x 1070-1079) --")
for nom, ch in (("CAP 1920 (arrivée)", CAP19), ("CAP 1920 (défilé)", CAP19B), ("CAP 1080x2400", CAP24)):
    im = ouvrir(ch); px = im.load()
    H = im.size[1]
    n = sum(1 for y in range(400, int(H * 0.72)) for x in range(1070, 1080)
            if sum(px[x, y]) / 3 > 55)
    print(f"   {nom}: pixels clairs dans la gouttière droite = {n}")
