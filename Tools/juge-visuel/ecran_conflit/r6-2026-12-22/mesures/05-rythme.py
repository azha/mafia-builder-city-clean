#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""05 — Rythme vertical : plaque crème, label de section, 1re carte, bandeau du bas, CTA.

La plaque crème est l'aplat le plus clair de l'écran : on la détecte par seuil absolu
(moyenne de ligne > 180 sur une bande centrale), ce qui ne dépend d'aucun repère supposé.

Contrôle POSITIF : la couleur de la plaque crème, attendue ÉGALE réf/jeu (médiane 40×40).
Contrôle NÉGATIF : la même détection sur la bande du titre (brun) doit renvoyer 0 ligne.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 05 — rythme vertical ===")


def runs_clairs(im, x0, x1, y0, y1, seuil):
    pr = profil_lignes(im, x0, x1)
    runs = []; d = None
    for y in range(y0, y1):
        if pr[y] > seuil and d is None:
            d = y
        elif pr[y] <= seuil and d is not None:
            runs.append((d, y - 1)); d = None
    if d is not None:
        runs.append((d, y1 - 1))
    return [r for r in runs if r[1] - r[0] >= 20]


def bords_h(im, y, seuil):
    px = im.load()
    xs = [x for x in range(0, im.size[0]) if sum(px[x, y]) / 3 > seuil]
    return (min(xs), max(xs)) if xs else None


CAS = [("RÉF cadre 59", REF, 400, 1800), ("CAP 1080x2400", CAP24, 450, 1900),
       ("CAP 1920 arrivée", CAP19, 400, 1400), ("CAP 1920 défilé", CAP19B, 350, 1400)]
res = {}
for nom, ch, y0, y1 in CAS:
    im = ouvrir(ch)
    print(f"\n-- {nom} --")
    pl = runs_clairs(im, 300, 700, y0, y1, 180)
    print(f"   plaque crème (lignes > 180) : {pl}")
    assert pl, "plaque introuvable"
    pa, pb = pl[0][0], pl[-1][1]          # la plaque est coupée par ses lignes de texte sombres
    bb = bords_h(im, (pa + pl[0][1]) // 2, 180)
    coul, n = mediane(im, 430, pa + 14, 470, pa + 54)
    print(f"   plaque : y {pa}..{pb}  hauteur={pb-pa+1} px   x {bb[0]}..{bb[1]}  largeur={bb[1]-bb[0]+1} px")
    print(f"   contrôle positif — couleur de la plaque (médiane 40x40) = {coul}  (n={n})")
    # contrôle négatif : la bande du titre ne doit PAS être détectée comme plaque
    neg = runs_clairs(im, 300, 700, y0, pa - 30, 180)
    print(f"   contrôle négatif — plaques détectées AU-DESSUS (bande de titre brune) : {len(neg)} (attendu 0)")
    res[nom] = dict(plaque=(pa, pb), bb=bb)

print("\n-- écarts de rythme (bas de la plaque crème → repères suivants) --")
LABEL = {"RÉF cadre 59": (874, 895), "CAP 1080x2400": (925, 952),
         "CAP 1920 arrivée": (824, 851), "CAP 1920 défilé": (604, 631)}
CARTE1 = {"RÉF cadre 59": 919, "CAP 1080x2400": 970,
          "CAP 1920 arrivée": 869, "CAP 1920 défilé": 649}
for nom in res:
    pa, pb = res[nom]["plaque"]
    la, lb = LABEL[nom]
    c1 = CARTE1[nom]
    print(f"   {nom}: plaque bas y={pb} → label top y={la} : {la-pb} px ;"
          f" label bas y={lb} → carte1 top y={c1} : {c1-lb} px")

print("\n-- liseré bas de la bande de titre → haut de la plaque crème --")
for nom, ch, lis in (("RÉF cadre 59", REF, 607), ("CAP 1080x2400", CAP24, 715)):
    pa = res[nom]["plaque"][0]
    print(f"   {nom}: bas du liseré y={lis} → haut de plaque y={pa} : {pa-lis} px")

print("\n-- le bandeau du bas est mesuré par 07 (colonne x=20, hors cartes) --")
