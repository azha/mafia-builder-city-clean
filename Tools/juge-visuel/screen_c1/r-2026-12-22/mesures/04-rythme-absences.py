#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Temps 3+5 — RYTHME vertical, parties ABSENTES, parties EN TROP, invariance de resolution.

Toutes les bornes sont relues ici depuis les pixels (les valeurs ecrites dans le tableau
viennent de ce script, pas de la main du juge).

CONTROLE POSITIF : les trois vides « filet de l'enseigne -> compteurs », « compteurs -> liste »
                   et la hauteur du CTA sont attendus EGAUX ; s'ils sortent egaux ET que les
                   autres sortent differents, l'instrument discrimine.
CONTROLE D'INVARIANCE : toute grandeur identique au px pres entre 1920 et 2400 est FIXE ;
                   elle se compare alors en px a la reference, sans excuse de gabarit.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_mes import ouvrir, groupes

J = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF = J + "screen_c1/reference-1080x2102.png"
C24 = J + "planches-client2-2026-12-22/E01_Journal_1080x2400.png"
C19 = J + "planches-client2-2026-12-22/E01_Journal_1080x1920.png"
B24 = J + "planches-client2-2026-12-22/E01_Journal_bas_1080x2400.png"
B19 = J + "planches-client2-2026-12-22/E01_Journal_bas_1080x1920.png"

OR = (176, 141, 62); BORD = (42, 54, 72)
_c = {}
def img(p):
    if p not in _c: _c[p] = ouvrir(p)
    return _c[p]

def bandes(p, x, y0, y1, cible, tol):
    """bandes horizontales de couleur `cible` rencontrees sur la colonne x."""
    px = img(p).load()
    ys = [y for y in range(y0, y1) if all(abs(px[x, y][k] - cible[k]) <= tol for k in range(3))]
    return groupes(ys)

print("=" * 92)
print("A. RYTHME VERTICAL — colonne x=60 (dans la gouttiere gauche du panneau)")
for nom, p, y0, y1 in [("REFERENCE", REF, 440, 2102), ("2400", C24, 500, 2400), ("1920", C19, 400, 1920)]:
    o = bandes(p, 60, y0, y1, OR, 25)
    b = bandes(p, 60, y0, y1, BORD, 14)
    print(f"  {nom:10s} filets OR  : {o}")
    print(f"  {'':10s} bords plaque: {b}")
print()
print("  lecture : [cerne haut] [filet de l'enseigne] ... [CTA haut] [CTA bas] [cerne bas]")

print()
print("=" * 92)
print("B. LARGEURS — compteurs et CTA (bords verticaux, 3 boites + le CTA)")
def bords_h(p, y):
    px = img(p).load(); out = []
    for x in range(0, 1080):
        c = px[x, y]
        if all(abs(c[k] - BORD[k]) <= 14 for k in range(3)) or all(abs(c[k] - OR[k]) <= 25 for k in range(3)):
            if out and x - out[-1][1] <= 1: out[-1][1] = x
            else: out.append([x, x])
    return [tuple(v) for v in out]

for nom, p, y in [("REFERENCE", REF, 770), ("2400", C24, 880), ("1920", C19, 780)]:
    bs = [b for b in bords_h(p, y) if 30 < b[0] < 1050]
    larg = [bs[i+1][1] - bs[i][0] + 1 for i in range(0, len(bs) - 1, 2)] if len(bs) >= 6 else None
    print(f"  {nom:10s} bords compteurs x={bs}")
    print(f"  {'':10s} largeurs des 3 boites = {larg}   (REFERENCE attendue : 3 x 312)")
for nom, p, y in [("REFERENCE", REF, 1903), ("2400", C24, 1929), ("1920", C19, 1449)]:
    px = img(p).load()
    xs = [x for x in range(30, 1050) if all(abs(px[x, y][k] - OR[k]) <= 25 for k in range(3))]
    g = [v for v in groupes(xs) if v[1] - v[0] > 100]
    print(f"  {nom:10s} CTA : {g}  largeur = {[v[1]-v[0]+1 for v in g]}")

print()
print("=" * 92)
print("C. ABSENT EN JEU")
print("  C1. filet laiton BAS qui ferme le cadre (REF y 2076-2078, pleine largeur)")
for nom, p, y0, y1 in [("REFERENCE", REF, 2020, 2102), ("2400", C24, 2030, 2400),
                       ("1920", C19, 1550, 1920), ("2400_bas", B24, 2030, 2400), ("1920_bas", B19, 1550, 1920)]:
    px = img(p).load()
    trouve = [y for y in range(y0, y1)
              if sum(1 for x in range(100, 980) if all(abs(px[x, y][k] - OR[k]) <= 40 for k in range(3))) > 790]
    print(f"     {nom:10s} -> {groupes(trouve) if trouve else 'AUCUN'}")

print("  C2. pastille d'ANGLE sous le district d'une carte A LA UNE")
print("      (REF : texte « ANGLE ACCIDENT » y 1121-1136 ; on compte les lignes d'encre")
print("       entre le district et le bord bas de la carte, pour chaque carte visible)")
CARTES = [("REFERENCE carte 1", REF, 118, 1000, 1066, 1187),
          ("2400 carte 1",      C24, 107, 1000, 1222, 1278),
          ("2400 carte 2",      C24, 107, 1000, 1560, 1608),
          ("2400 carte 3",      C24, 107, 1000, 1830, 1858),
          ("2400_bas carte",    B24, 107, 1000, 1195, 1251)]
for nom, p, x0, x1, y0, y1 in CARTES:
    g = img(p).convert("L"); px = g.load()
    ys = [y for y in range(y0, y1) if sum(1 for x in range(x0, x1) if px[x, y] > 70) > 2]
    print(f"     {nom:20s} y {y0}-{y1} : lignes d'encre apres le district -> {groupes(ys) if ys else 'AUCUNE'}")

print()
print("=" * 92)
print("D. EN TROP EN JEU (absent de la reference)")
px = img(C24).load()
xs = [x for x in range(960, 1030) if abs(px[x, 1100][0] - 130) < 25 and abs(px[x, 1100][2] - 103) < 25]
ys = [y for y in range(950, 1860) if abs(px[998, y][0] - 130) < 25 and abs(px[998, y][2] - 103) < 25]
print(f"  D1. ascenseur de la liste (2400) : x {groupes(xs)}  y {groupes(ys)}  teinte {px[998,1100]}")
for nom, p in [("REFERENCE", REF), ("2400", C24)]:
    px2 = img(p).load()
    f = [y for y in range(0, 452)
         if sum(1 for x in range(100, 1000) if all(abs(px2[x, y][k] - OR[k]) <= 45 for k in range(3))) > 400]
    print(f"  D2. filet OR plein travers le HUD, {nom:10s} -> {groupes(f) if f else 'AUCUN'}")
px = img(C24).load()
d = [(x, y) for y in range(200, 250) for x in range(500, 580)
     if all(abs(px[x, y][k] - OR[k]) <= 45 for k in range(3))]
print(f"  D3. losange OR sous le medaillon (2400) : {len(d)} px, "
      f"bbox {(min(p[0] for p in d), min(p[1] for p in d), max(p[0] for p in d), max(p[1] for p in d)) if d else None}")
print("  D4. barre d'onglets du shell (EMPIRE/FAMILLE/FILIERE/PLUS) : encre dans les medaillons")
for cx in (258, 445, 632, 820):
    g = img(C24).convert("L"); p2 = g.load()
    n = sum(1 for y in range(2200, 2300) for x in range(cx - 55, cx + 55) if p2[x, y] > 55)
    print(f"     medaillon x~{cx} : {n} px d'encre (> 55/255) dans 110x100")
