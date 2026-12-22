#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""01 — Rythme vertical et cadre de la REFERENCE seule (temps 1).
Imprime la taille des images ouvertes (preuve de lecture du bon fichier).
Controle positif : la largeur declaree par l'INDEX (1080 px = 300 CSS, x3,6).
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))   # Tools/juge-visuel
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")

im = Image.open(REF).convert("RGB")
W, H = im.size
print("REF  :", os.path.basename(REF))
print("taille:", im.size, im.mode)
print("CONTROLE POSITIF largeur =", W, "attendu 1080 ->", "OK" if W == 1080 else "ECHEC")
print("CONTROLE POSITIF hauteur =", H, "attendu 2102 ->", "OK" if H == 2102 else "ECHEC")
px = im.load()


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


# --- cadre .tel : chercher la premiere/derniere colonne et ligne NON uniformement noires
def row_stats(y):
    s = 0.0
    mx = 0
    for x in range(0, W, 4):
        l = lum(px[x, y])
        s += l
        if l > mx:
            mx = l
    return s / (W / 4), mx


print()
print("--- profil de lignes (y, luminance moyenne, max) tous les 20 px ---")
prof = []
for y in range(0, H, 2):
    m, mx = row_stats(y)
    prof.append((y, m, mx))
for y, m, mx in prof:
    if y % 20 == 0:
        print("y=%4d  moy=%6.2f  max=%6.2f" % (y, m, mx))

print()
print("--- frontieres : |d moy| > 4 entre deux lignes echantillonnees ---")
for i in range(1, len(prof)):
    d = prof[i][1] - prof[i - 1][1]
    if abs(d) > 4:
        print("y=%4d  d=%+6.2f  (moy %6.2f -> %6.2f)" % (prof[i][0], d, prof[i - 1][1], prof[i][1]))

print()
print("--- colonnes extremes : luminance de la colonne x pour y au milieu du rail (y=940) ---")
for x in list(range(0, 24)) + list(range(W - 24, W)):
    print("x=%4d  rgb=%s" % (x, px[x, 940]))

print()
print("--- coin haut-gauche : premiere ligne ou un pixel non-noir apparait ---")
for y in range(0, 60):
    first = None
    for x in range(0, 200):
        if lum(px[x, y]) > 8:
            first = (x, px[x, y])
            break
    print("y=%3d first_non_noir=%s" % (y, first))
    if first and y > 12:
        break
