#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""11 — (a) lisibilite du nom du premier : fond LOCAL sous le texte, contraste WCAG
       (b) part d'aire du creme du CTA (l'ancre claire de l'ecran)
       (c) parts verticales des zones, en % de la hauteur d'ecran
Controle positif : le contraste du libelle du CTA (encre 147,64,44 sur creme 217,204,169) doit
sortir identique dans les deux images, les deux couleurs etant mesurees egales au script 09/10.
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


def lin(u):
    u /= 255.0
    return u / 12.92 if u <= 0.04045 else ((u + 0.055) / 1.055) ** 2.4


def L(c):
    return 0.2126 * lin(c[0]) + 0.7152 * lin(c[1]) + 0.0722 * lin(c[2])


def contraste(a, b):
    la, lb = L(a), L(b)
    if la < lb:
        la, lb = lb, la
    return (la + 0.05) / (lb + 0.05)


print("=== CONTROLE POSITIF : contraste du libelle du CTA, memes couleurs des deux cotes ===")
print("  encre (147,64,44) sur creme (217,204,169) = %.2f:1" % contraste((147, 64, 44), (217, 204, 169)))
print()

print("=== (a) fond LOCAL sous le nom du premier (bande de 6 px sous le texte) ===")


def fonds_locaux(im, x0, x1, y):
    px = im.load()
    vals = {}
    for x in range(x0, x1):
        c = px[x, y]
        vals[c] = vals.get(c, 0) + 1
    return sorted(vals.items(), key=lambda t: -t[1])[:6]


# REF : nom y 1047..1073 -> fond juste dessous, y=1080 ; CAP : nom y 1398..1424 -> y=1432
print("  REF fond sous le nom, y=1080, x 120..300 :")
for c, n in fonds_locaux(ims["REF"], 120, 300, 1080):
    print("     %s  x%d px  L_rel=%.4f" % (c, n, L(c)))
print("  CAP fond sous le nom, y=1432, x 60..370 :")
for c, n in fonds_locaux(ims["CAP"], 60, 370, 1432):
    print("     %s  x%d px  L_rel=%.4f" % (c, n, L(c)))
print()
print("  contraste du creme de nom (217,204,169) sur chacun de ces fonds :")
print("     REF fond (19,16,11)   : %.2f:1" % contraste((217, 204, 169), (19, 16, 11)))
print("     CAP fond de bandeau (33,22,12) : %.2f:1" % contraste((217, 204, 169), (33, 22, 12)))
print("     CAP rectangle chaud (119,75,40): %.2f:1" % contraste((217, 204, 169), (119, 75, 40)))
print()

print("=== (b) part d'aire du creme du CTA ===")
for k, (x0, y0, x1, y1, Htot) in (("REF", (39, 1683, 1041, 1891, 2094)),
                                  ("CAP", (36, 2047, 1044, 2213, 2400))):
    aire = (x1 - x0 + 1) * (y1 - y0 + 1)
    tot = (1074 if k == "REF" else 1080) * Htot
    print("  %s CTA %dx%d = %d px, soit %.2f %% de l'ecran"
          % (k, x1 - x0 + 1, y1 - y0 + 1, aire, 100.0 * aire / tot))
print()

print("=== (c) parts verticales des zones (% de la hauteur d'ecran) ===")
zones_ref = [("chrome", 4, 220), ("decor photo", 220, 719), ("bandeau sombre", 720, 922),
             ("rail d'or", 923, 993), ("noms + legendes", 994, 1150),
             ("buste + bulle", 1190, 1646), ("CTA", 1683, 1891), ("archives", 1935, 2053)]
zones_cap = [("chrome", 0, 0), ("decor photo", 0, 1295), ("bandeau sombre", 1296, 1461),
             ("rail d'or", 1462, 1552), ("noms + legendes", 1390, 1430),
             ("buste + bulle", 1570, 1989), ("CTA", 2047, 2213), ("archives", 2242, 2363)]
for k, z, H in (("REF", zones_ref, 2094), ("CAP", zones_cap, 2400)):
    print("  --- %s (H=%d) ---" % (k, H))
    for nom, a, b in z:
        print("     %-18s y %5d..%5d  h=%4d  %5.1f %%" % (nom, a, b, b - a, 100.0 * (b - a) / H))
print()
print("  bloc de contenu (haut de la ligne du soir -> bas des archives) :")
print("     REF y 661..2053 = %d px = %.1f %% de 2094" % (2053 - 661, 100.0 * (2053 - 661) / 2094))
print("     CAP y 1031..2363 = %d px = %.1f %% de 2400" % (2363 - 1031, 100.0 * (2363 - 1031) / 2400))
