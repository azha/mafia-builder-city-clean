#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""08 — (a) bandeau : texture (la photo transparait-elle ?) et rectangles durs
       (b) queue : la bordure de la bulle passe-t-elle DEVANT la queue ?
       (c) hauteurs de capitale des textes qui portent la lecture
       (d) rangee 'Escalades archivees'
Controle positif : la hauteur de capitale du mot 'Escalades' (meme mot, meme role, meme langue
dans les deux images) doit coincider a <= 1 px ou 5 % si l'instrument mesure bien.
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
    print("%s : %s taille=%s" % (k, os.path.basename(p), im.size))
print()


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


print("=== (a1) TEXTURE du bandeau : ecart-type de la luminance sur une bande sans rectangle ===")
for k, (y0, y1, x0, x1) in (("REF", (800, 900, 560, 650)), ("CAP", (1290, 1390, 700, 770))):
    px = ims[k].load()
    vals = [lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1)]
    mu = sum(vals) / len(vals)
    sd = (sum((v - mu) ** 2 for v in vals) / len(vals)) ** 0.5
    print("  %s zone x %d..%d y %d..%d : moy=%.2f  ecart-type=%.2f  (texture si > 3)"
          % (k, x0, x1, y0, y1, mu, sd))
print()

print("=== (a2) rectangles durs du bandeau (CAP) : extension verticale, x=540 ===")
px = ims["CAP"].load()
for y in range(1290, 1470, 6):
    print("    CAP x=540 y=%4d %s" % (y, px[540, y]))
print()
print("  --- meme colonne dans la REFERENCE (x=540, bandeau y 715..925) ---")
px = ims["REF"].load()
for y in range(715, 930, 7):
    print("    REF x=540 y=%4d %s" % (y, px[540, y]))
print()

print("=== (a3) durete des bords : |dL| maximal sur le bord gauche d'un motif du bandeau ===")
for k, (y, x0, x1) in (("REF", (860, 425, 445)), ("CAP", (1330, 515, 535))):
    px = ims[k].load()
    g = [abs(lum(px[x + 1, y]) - lum(px[x, y])) for x in range(x0, x1)]
    print("  %s y=%d x %d..%d : |dL| max = %.1f par px" % (k, y, x0, x1, max(g)))
print()

print("=== (b) la bordure de la bulle passe-t-elle devant la queue ? ===")
print("  colonne du bord gauche du corps de bulle, a la hauteur de la queue")
for k, (xb, y) in (("REF", (291, 1568)), ("CAP", (292, 1920))):
    px = ims[k].load()
    print("  %s :" % k, " ".join("x%d=%s" % (x, px[x, y]) for x in range(xb - 4, xb + 6)))
print("  (une bordure continue = une ligne claire a x=bord ; absente = la queue rejoint la bulle)")
print()

print("=== (c) hauteurs de capitale ===")


def cap_height(im, x0, y0, x1, y1, seuil):
    """hauteur de l'encre claire sur la fenetre donnee"""
    px = im.load()
    ys = [y for y in range(y0, y1)
          if any(lum(px[x, y]) > seuil for x in range(x0, x1))]
    return (min(ys), max(ys), max(ys) - min(ys) + 1) if ys else None


# 'Escalades' : REF y ~1960..2010 x 70..300 ; CAP y ~2290..2340 x 60..300
print("  CONTROLE POSITIF 'Escalades' (meme mot) :")
print("    REF :", cap_height(ims["REF"], 70, 1960, 300, 2020, 110))
print("    CAP :", cap_height(ims["CAP"], 60, 2280, 300, 2350, 110))
# nom du premier dans la file
print("  nom du premier dans la file :")
print("    REF 'Lt. Kane' :", cap_height(ims["REF"], 125, 1040, 295, 1080, 110))
print("    CAP 'Lt. Voss' :", cap_height(ims["CAP"], 60, 1392, 210, 1440, 110))
# ligne du soir
print("  ligne du soir :")
print("    REF :", cap_height(ims["REF"], 64, 650, 1015, 700, 110))
print("    CAP :", cap_height(ims["CAP"], 72, 1020, 1010, 1070, 110))
# titre de la bulle
print("  titre de la bulle (or) :")
print("    REF 'Lt. Kane' :", cap_height(ims["REF"], 335, 1225, 545, 1280, 110))
print("    CAP 'Lt. Voss' :", cap_height(ims["CAP"], 330, 1600, 525, 1655, 110))
print()

print("=== (d) rangee 'Escalades archivees' : cartouche et contenu ===")


def bbox(im, x0, y0, x1, y1, pred):
    px = im.load()
    mnx = mny = 10 ** 9
    mxx = mxy = -1
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                mnx = min(mnx, x); mxx = max(mxx, x)
                mny = min(mny, y); mxy = max(mxy, y)
    return None if mxx < 0 else (mnx, mny, mxx, mxy, mxx - mnx + 1, mxy - mny + 1)


def encre(c):
    return lum(c) > 70


print("  REF encre de la rangee (y 1930..2075) :", bbox(ims["REF"], 20, 1930, 1070, 2075, encre))
print("  CAP encre de la rangee (y 2250..2395) :", bbox(ims["CAP"], 20, 2250, 1070, 2395, encre))
print("  colonnes occupees par l'encre (histogramme grossier, pas de 20 px) :")
for k, (y0, y1) in (("REF", (1930, 2075)), ("CAP", (2250, 2395))):
    px = ims[k].load()
    cols = []
    for x0 in range(20, 1070, 20):
        n = sum(1 for y in range(y0, y1) for x in range(x0, x0 + 20) if encre(px[x, y]))
        cols.append((x0, n))
    print("   %s :" % k, " ".join("%d:%d" % c for c in cols if c[1] > 20))
