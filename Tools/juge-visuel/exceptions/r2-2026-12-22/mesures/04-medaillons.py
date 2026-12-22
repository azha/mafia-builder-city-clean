#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""04 — Medaillons de la file et buste detache : bbox de l'ENCRE (pas d'un rectangle suppose).
Critere : pixel 'navy' du sunburst  (B - R >= 12 et B >= 35)  OU  'or de liseré' (R>150, R-B>=90).
Controle positif  : la bbox navy du medaillon detache REF doit etre carree a +-3 % (la maquette
                    dessine un carre arrondi) -> si l'instrument la trouve carree, il mesure bien.
Controle negatif  : la meme mesure sur le medaillon detache de la CAPTURE doit, elle, discriminer.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))   # Tools/juge-visuel
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")
CAP = os.path.join(R, "passe-complete-2026-12-22",
                   "066-screen-5-exceptions-1080x2400.png")

ims = {}
for k, p in (("REF", REF), ("CAP", CAP)):
    im = Image.open(p).convert("RGB")
    ims[k] = im
    print("%s : %s taille=%s mode=%s" % (k, os.path.basename(p), im.size, im.mode))
print()


def navy(c):
    r, g, b = c
    return (b - r) >= 12 and b >= 35


def orliseré(c):
    r, g, b = c
    return r > 150 and (r - b) >= 90


def bbox(im, x0, y0, x1, y1, pred):
    px = im.load()
    minx = miny = 10 ** 9
    maxx = maxy = -1
    n = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                n += 1
                if x < minx:
                    minx = x
                if x > maxx:
                    maxx = x
                if y < miny:
                    miny = y
                if y > maxy:
                    maxy = y
    if maxx < 0:
        return None
    return (minx, miny, maxx, maxy, maxx - minx + 1, maxy - miny + 1, n)


def dire(nom, b):
    if b is None:
        print("  %-34s : AUCUN pixel" % nom)
        return
    print("  %-34s : x %d..%d (l=%d)  y %d..%d (h=%d)  ratio h/l=%.3f  n=%d"
          % (nom, b[0], b[2], b[4], b[1], b[3], b[5], b[5] / float(b[4]), b[6]))


print("=== medaillons de la FILE (navy du sunburst) ===")
print("REF (fenetres choisies a l'oeil sur la planche, elargies) :")
dire("REF file  medaillon 1 (premier)", bbox(ims["REF"], 80, 780, 350, 1010, navy))
dire("REF file  medaillon 2 (ville)", bbox(ims["REF"], 410, 840, 580, 1010, navy))
dire("REF file  medaillon 3", bbox(ims["REF"], 650, 820, 840, 1010, navy))
print("CAP :")
dire("CAP file  medaillon 1 (premier)", bbox(ims["CAP"], 80, 1120, 350, 1390, navy))
print()

print("=== buste DETACHE (sous la file, a gauche de la bulle) ===")
dire("REF buste detache (navy)", bbox(ims["REF"], 20, 1420, 290, 1660, navy))
dire("REF buste detache (or liseré)", bbox(ims["REF"], 20, 1420, 290, 1660, orliseré))
dire("CAP buste detache (navy)", bbox(ims["CAP"], 20, 1560, 290, 1990, navy))
dire("CAP buste detache (or liseré)", bbox(ims["CAP"], 20, 1560, 290, 1990, orliseré))
print()

print("=== BULLE (fond navy du panneau de parole) ===")
dire("REF bulle", bbox(ims["REF"], 260, 1180, 1070, 1660, navy))
dire("CAP bulle", bbox(ims["CAP"], 260, 1560, 1070, 1990, navy))
print()

print("=== RAIL d'or : rappel (script 03) ===")
print("  REF rail y 923..993 (h=71)   CAP rail y 1462..1552 (h=91)")
print()

print("=== Position de la file PAR RAPPORT au rail ===")
for k, mb, rail in (("REF", bbox(ims["REF"], 80, 780, 350, 1010, navy), (923, 993)),
                    ("CAP", bbox(ims["CAP"], 80, 1120, 350, 1390, navy), (1462, 1552))):
    if mb:
        print("  %s : bas du medaillon 1 = y %d ; haut du rail = y %d ; "
              "recouvrement = %d px (negatif = ecart)"
              % (k, mb[3], rail[0], mb[3] - rail[0]))
