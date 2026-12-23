#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""10 — (a) les BORDURES 1 px (bulle, pastille, cartouche) : une seule cause possible ?
       (b) medaillon de la file : carre ou non, mesure sur son lisere, colonne/ligne centrales
       (c) palette globale quantifiee des deux images
Controle positif : le creme du CTA (217,204,169) est identique dans les deux (script 09) ;
on le re-echantillonne ici comme temoin que l'instrument lit les memes octets.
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


print("=== CONTROLE POSITIF : creme du CTA ===")
print("  REF (540,1750) =", ims["REF"].load()[540, 1750],
      "  CAP (540,2080) =", ims["CAP"].load()[540, 2080])
print()

print("=== (a) bordure de la BULLE, bord DROIT, loin de tout coin ===")
for k, (y, x0, x1) in (("REF", (1400, 1030, 1050)), ("CAP", (1800, 1033, 1053))):
    px = ims[k].load()
    print("  %s y=%d :" % (k, y), " ".join("x%d=%s" % (x, px[x, y]) for x in range(x0, x1)))
print()

print("=== (a2) bordure de la PASTILLE (pilule) ===")
for k, (y, x0, x1) in (("REF", (1390, 330, 348)), ("CAP", (1730, 326, 344))):
    px = ims[k].load()
    print("  %s y=%d :" % (k, y), " ".join("x%d=%s" % (x, px[x, y]) for x in range(x0, x1)))
print()

print("=== (a3) bordure du CARTOUCHE d'archives (trait du bas) ===")
for k, (x, y0, y1) in (("REF", (540, 2046, 2060)), ("CAP", (540, 2356, 2370))):
    px = ims[k].load()
    print("  %s x=%d :" % (k, x), " ".join("y%d=%s" % (y, px[x, y]) for y in range(y0, y1)))
print()

print("=== (b) medaillon de la FILE : lisere, colonne centrale et ligne centrale ===")
for k, (xc, y0, y1) in (("REF", (208, 770, 1015)), ("CAP", (205, 1130, 1370))):
    px = ims[k].load()
    ys = [y for y in range(y0, y1) if px[xc, y][0] > 150 and px[xc, y][0] - px[xc, y][2] >= 90]
    print("  %s colonne x=%d : lisere d'or aux y %s ... %s  (haut=%d bas=%d hauteur=%d)"
          % (k, xc, ys[:4], ys[-4:], ys[0], ys[-1], ys[-1] - ys[0] + 1))
for k, (yc, x0, x1) in (("REF", (900, 90, 340)), ("CAP", (1250, 90, 340))):
    px = ims[k].load()
    xs = [x for x in range(x0, x1) if px[x, yc][0] > 150 and px[x, yc][0] - px[x, yc][2] >= 90]
    print("  %s ligne  y=%d : lisere d'or aux x %s ... %s  (gauche=%d droite=%d largeur=%d)"
          % (k, yc, xs[:4], xs[-4:], xs[0], xs[-1], xs[-1] - xs[0] + 1))
print()

print("=== (c) palette globale quantifiee (16 couleurs, % d'aire) ===")
for k in ("REF", "CAP"):
    im = ims[k]
    # on retire le cadre .tel de la reference pour ne pas compter sa bordure
    if k == "REF":
        im = im.crop((3, 4, 1077, 2098))
    q = im.resize((216, int(216 * im.size[1] / im.size[0]))).quantize(colors=16)
    pal = q.getpalette()
    tot = q.size[0] * q.size[1]
    cols = sorted(q.getcolors(), reverse=True)
    print("  --- %s (zone %s) ---" % (k, im.size))
    for n, i in cols[:8]:
        print("     %5.1f %%  rgb(%3d,%3d,%3d)  L=%5.1f"
              % (100.0 * n / tot, pal[3 * i], pal[3 * i + 1], pal[3 * i + 2],
                 lum((pal[3 * i], pal[3 * i + 1], pal[3 * i + 2]))))
    # luminance moyenne
    px = im.load()
    s = 0.0
    n = 0
    for y in range(0, im.size[1], 4):
        for x in range(0, im.size[0], 4):
            s += lum(px[x, y])
            n += 1
    print("     luminance moyenne = %.2f" % (s / n))
