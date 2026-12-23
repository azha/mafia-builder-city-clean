#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""06 — Plaque de réplique (graisse des emphases), badge de la carte 1, bandeau bas et CTA.

Graisse : à hauteur de capitale égale et famille égale (DejaVu Serif des deux côtés, cf.
dossier §Polices), le GRAS se mesure par la densité d'encre d'un même mot — on compare
« Lt. Kest », présent à l'identique dans les deux images.

La GRAISSE est mesurée par 06b (chasse par mot) : la densité sous seuil fixe porte un
plancher d'anti-crénelage, mesuré là-bas, qui la disqualifie comme preuve.
Contrôle POSITIF : le liseré du badge, 3 px et (138,106,34) des deux côtés.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 06 — plaque, badge, bandeau bas, CTA ===")


def lignes_sombres(im, x0, x1, y0, y1, seuil=150):
    """Dans la plaque crème : les bandes de lignes de texte (encre sombre)."""
    px = im.load()
    runs = []; d = None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if sum(px[x, y]) / 3 < seuil)
        if n >= 3 and d is None:
            d = y
        elif n < 3 and d is not None:
            runs.append((d, y - 1)); d = None
    if d is not None:
        runs.append((d, y1 - 1))
    return [r for r in runs if r[1] - r[0] >= 6]


def mot(im, x0, x1, y0, y1, seuil=150):
    """bbox + densité d'encre sombre d'une fenêtre contenant un mot."""
    px = im.load()
    xa = ya = 10**9; xb = yb = -1; n = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if sum(px[x, y]) / 3 < seuil:
                n += 1
                xa = min(xa, x); xb = max(xb, x); ya = min(ya, y); yb = max(yb, y)
    if n == 0:
        return None, 0, 0.0
    aire = (xb - xa + 1) * (yb - ya + 1)
    return (xa, ya, xb, yb), n, n / float(aire)


print("\n-- lignes de texte de la plaque crème --")
for nom, ch, pa, pb in (("RÉF cadre 59", REF, 643, 840), ("CAP 1080x2400", CAP24, 725, 919)):
    im = ouvrir(ch)
    ls = lignes_sombres(im, 230, 1010, pa, pb)
    print(f"   {nom}: {len(ls)} lignes {ls}")
    for i, (a, b) in enumerate(ls):
        bb, n, d = mot(im, 230, 1010, a, b + 1)
        print(f"      ligne {i+1}: y {a}..{b}  h={b-a+1}  x {bb[0]}..{bb[2]}  "
              f"largeur={bb[2]-bb[0]+1}  encre={n}  densité={d:.3f}")

print("\n-- graisse : voir 06b (segmentation en mots, chasse + densité) --")

print("\n-- badge de la carte 1 (réf « CE SOIR » / jeu « EN COURS ») --")
# fenêtre SERRÉE : le liseré or de la carte sélectionnée court à x=50 et x>1026, et en
# y=919/1089 (réf) — toute fenêtre plus large mesure la carte, pas le badge.
ORR = lambda c: c[0] > 130 and c[1] > 95 and c[2] < 100
for nom, ch, ya, yb in (("RÉF cadre 59", REF, 935, 1075), ("CAP 1080x2400", CAP24, 985, 1122)):
    im = ouvrir(ch); px = im.load()
    bb, n = encre_bbox(im, 800, ya, 1014, yb, ORR)
    h = bb[3] - bb[1] + 1
    # épaisseur du liseré : nombre de lignes « pleines » en haut de la boîte
    pleines = [y for y in range(bb[1], bb[1] + 10)
               if sum(1 for x in range(bb[0], bb[2] + 1) if ORR(px[x, y])) > 100]
    bord, _ = mediane(im, bb[0], bb[1] + h // 2 - 6, bb[0] + 3, bb[1] + h // 2 + 6)
    print(f"   {nom}: boîte du badge = {bb}  {bb[2]-bb[0]+1}x{h} px  "
          f"liseré {len(pleines)} px  couleur={bord}  encre or={n}")
print("   (l'encre or diffère parce que le MOT diffère : « CE SOIR » 7 signes / « EN COURS » 8)")

print("\n-- bouton CTA : boîte par son liseré (colonne x=60) --")
for nom, ch, d, f in (("RÉF cadre 59", REF, 1900, 2080), ("CAP 1080x2400", CAP24, 1960, 2140)):
    im = ouvrir(ch); px = im.load()
    lig = [y for y in range(d, f) if px[60, y][0] > 70 and px[60, y][0] - px[60, y][2] > 25]
    xs = [x for x in range(20, 1060)
          if px[x, lig[0]][0] > 70 and px[x, lig[0]][0] - px[x, lig[0]][2] > 25]
    print(f"   {nom}: liseré du bouton sur x=60 aux lignes {lig[:4]} … {lig[-4:]}  "
          f"⇒ hauteur={lig[-1]-lig[0]+1} px ; sur la LIGNE HAUTE y={lig[0]} "
          f"(dans les arrondis) : x {min(xs)}..{max(xs)} = {max(xs)-min(xs)+1} px — la largeur "
          "pleine de la boîte est donnée par 07 (bbox)")
