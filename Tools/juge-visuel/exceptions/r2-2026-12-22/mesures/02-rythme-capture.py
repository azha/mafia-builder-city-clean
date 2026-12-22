#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""02 — Rythme vertical de la CAPTURE depuis ses propres pixels (temps 2).
Controles : taille imprimee ; controle positif = largeur 1080 ; controle negatif =
on verifie que le profil DISCRIMINE (ecart type des moyennes de lignes > 20).
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))   # Tools/juge-visuel
CAP = os.path.join(R, "passe-complete-2026-12-22",
                   "066-screen-5-exceptions-1080x2400.png")

im = Image.open(CAP).convert("RGB")
W, H = im.size
print("CAP  :", os.path.basename(CAP))
print("taille:", im.size, im.mode)
print("CONTROLE POSITIF largeur =", W, "attendu 1080 ->", "OK" if W == 1080 else "ECHEC")
print("CONTROLE POSITIF hauteur =", H, "attendu 2400 ->", "OK" if H == 2400 else "ECHEC")
px = im.load()


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


prof = []
for y in range(0, H, 2):
    s = 0.0
    mx = 0.0
    for x in range(0, W, 4):
        l = lum(px[x, y])
        s += l
        if l > mx:
            mx = l
    prof.append((y, s / (W / 4), mx))

moys = [p[1] for p in prof]
mu = sum(moys) / len(moys)
var = sum((m - mu) ** 2 for m in moys) / len(moys)
print("CONTROLE NEGATIF  ecart-type des moyennes de lignes = %.2f (doit etre > 20 pour discriminer)"
      % (var ** 0.5), "->", "OK" if var ** 0.5 > 20 else "ECHEC")

print()
print("--- profil de lignes tous les 20 px ---")
for y, m, mx in prof:
    if y % 20 == 0:
        print("y=%4d  moy=%6.2f  max=%6.2f" % (y, m, mx))

print()
print("--- frontieres : |d moy| > 6 ---")
for i in range(1, len(prof)):
    d = prof[i][1] - prof[i - 1][1]
    if abs(d) > 6:
        print("y=%4d  d=%+7.2f  (moy %6.2f -> %6.2f)" % (prof[i][0], d, prof[i - 1][1], prof[i][1]))

print()
print("--- haut de l'image : y 0..40, pixel median de la ligne (x=540) et max de ligne ---")
for y in range(0, 42, 2):
    row = [px[x, y] for x in range(0, W, 8)]
    mx = max(row, key=lum)
    print("y=%3d  px(540)=%s  max_ligne=%s" % (y, px[540, y], mx))

print()
print("--- bords lateraux a y=1500 (bande d'or supposee) ---")
for x in list(range(0, 10)) + list(range(W - 10, W)):
    print("x=%4d rgb=%s" % (x, px[x, 1500]))
