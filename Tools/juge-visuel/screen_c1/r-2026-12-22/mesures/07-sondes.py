#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Sondes ponctuelles : les grandeurs du rapport qui ne tenaient pas dans 01-05.
Produit P18, P23, C6, C11 et S3. Chaque sonde est un run de couleur le long d'une ligne.

CONTROLE POSITIF : la largeur de l'enseigne et celle du panneau de liste, mesurees
                   independamment, doivent tomber sur la MEME valeur dans chaque image
                   (980 dans la reference, 988 en jeu) — sinon la sonde derive.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_mes import ouvrir, groupes

J = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF = J + "screen_c1/reference-1080x2102.png"
C24 = J + "planches-client2-2026-12-22/E01_Journal_1080x2400.png"
B24 = J + "planches-client2-2026-12-22/E01_Journal_bas_1080x2400.png"
_c = {}
def img(p):
    if p not in _c: _c[p] = ouvrir(p)
    return _c[p]

def runs(p, axe, c, d0, d1, tol=8):
    px = img(p).load()
    get = (lambda i: px[c, i]) if axe == "v" else (lambda i: px[i, c])
    out, deb, cur = [], d0, get(d0)
    for i in range(d0 + 1, d1):
        v = get(i)
        if max(abs(v[k] - cur[k]) for k in range(3)) > tol:
            out.append((deb, i - 1, i - deb, cur)); deb, cur = i, v
    out.append((deb, d1 - 1, d1 - deb, cur))
    return out

def montre(titre, p, axe, c, d0, d1, tol=8, garde=None):
    print(f"  {titre}")
    for a, b, n, col in runs(p, axe, c, d0, d1, tol):
        if garde is None or n >= garde:
            print(f"      {a:5d}-{b:5d}  ({n:4d} px)  rgb{col}")

print("=" * 86)
print("P23 — largeur de l'enseigne et du panneau de liste (CONTROLE POSITIF : meme valeur)")
montre("REFERENCE  enseigne  y=482", REF, "h", 482, 0, 1080, 8, 50)
montre("REFERENCE  panneau   y=826", REF, "h", 826, 0, 1080, 8, 50)
montre("JEU 2400   enseigne  y=541", C24, "h", 541, 0, 1080, 8, 50)
montre("JEU 2400   panneau   y=948", C24, "h", 948, 0, 1080, 8, 50)

print()
print("=" * 86)
print("P18 — aile or de la breve .actif (temoin : .actif des DEUX cotes)")
montre("REFERENCE  y=1215", REF, "h", 1215, 70, 120, 8)
montre("JEU _bas   y=1285", B24, "h", 1285, 70, 120, 8)

print()
print("=" * 86)
print("C6 — hauteur des rangees de breves et vides entre elles (colonne x=90)")
montre("REFERENCE  x=90, y 1190-1600", REF, "v", 90, 1190, 1600, 8, 8)
montre("JEU _bas   x=90, y 1240-1870", B24, "v", 90, 1240, 1870, 8, 8)

print()
print("=" * 86)
print("C11 — retrait haut du panneau de liste et vide carte -> 1re breve (colonne x=995/997)")
montre("REFERENCE  x=995, y 820-1340", REF, "v", 995, 820, 1340, 6, 8)
montre("JEU _bas   x=997, y 940-1290", B24, "v", 997, 940, 1290, 6, 8)

print()
print("=" * 86)
print("S3 — fioriture grise du HUD vs encre or de « 10 000 EUR » (chrome du shell)")
px = img(C24).load()
def bbox(x0, y0, x1, y1, test):
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if test(px[x, y])]
    return (min(p[0] for p in pts), min(p[1] for p in pts),
            max(p[0] for p in pts), max(p[1] for p in pts)) if pts else None
f = bbox(0, 50, 70, 100, lambda c: c[0] > 45 and c[1] > 45 and abs(c[0] - c[2]) < 12)
o = bbox(0, 50, 260, 110, lambda c: c[0] > 180 and c[1] > 130 and c[2] < 140)
print(f"      fioriture grise : {f}")
print(f"      encre or        : {o}")
if f and o:
    rx = (max(f[0], o[0]), min(f[2], o[2])); ry = (max(f[1], o[1]), min(f[3], o[3]))
    print(f"      recouvrement    : x {rx[0]}-{rx[1]} · y {ry[0]}-{ry[1]}"
          if rx[0] <= rx[1] and ry[0] <= ry[1] else "      recouvrement    : aucun")
