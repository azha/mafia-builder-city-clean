#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""05 — (a) medaillon de file mesure sur son LISERE d'or (encre, pas boite supposee)
       (b) QUEUE de la bulle : saillie a gauche du corps de la bulle
       (c) marqueur ▼ au-dessus du premier
       (d) trait de gravite sous le medaillon : couleur echantillonnee a >=3 px des bords
Controle positif : lisere d'or du buste detache REF -> carre 216x216 (deja vu au script 04).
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


def orlis(c):
    r, g, b = c
    return r > 150 and (r - b) >= 90


def navy(c):
    r, g, b = c
    return (b - r) >= 12 and b >= 35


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


print("=== (a) medaillon 1 de la FILE, sur son lisere d'or ===")
for k, w in (("REF", (80, 780, 360, 1015)), ("CAP", (80, 1120, 360, 1400))):
    b = bbox(ims[k], w[0], w[1], w[2], w[3], orlis)
    print("  %s : x %d..%d (l=%d) y %d..%d (h=%d) ratio h/l=%.3f"
          % (k, b[0], b[2], b[4], b[1], b[3], b[5], b[5] / float(b[4])))
print()

print("=== (b) QUEUE de la bulle : x le plus a gauche du navy, ligne par ligne ===")
for k, (y0, y1, xr) in (("REF", (1480, 1620, 240)), ("CAP", (1860, 1990, 270))):
    px = ims[k].load()
    gauche = {}
    for y in range(y0, y1, 4):
        xm = None
        for x in range(xr, xr + 120):
            if navy(px[x, y]):
                xm = x
                break
        gauche[y] = xm
    base = max(v for v in gauche.values() if v is not None)
    print("  %s : bord gauche du corps (max) = x %d" % (k, base))
    for y in sorted(gauche):
        v = gauche[y]
        sail = (base - v) if v is not None else None
        print("    y=%4d bord=%s saillie=%s px" % (y, v, sail))
print()

print("=== (c) marqueur ▼ au-dessus du premier (or vif, au-dessus du medaillon) ===")
for k, w in (("REF", (120, 740, 320, 800)), ("CAP", (120, 1090, 320, 1155))):
    b = bbox(ims[k], w[0], w[1], w[2], w[3], orlis)
    if b is None:
        print("  %s : AUCUN pixel d'or vif dans la fenetre %s" % (k, w))
    else:
        px = ims[k].load()
        cy = (b[1] + b[3]) // 2
        cx = (b[0] + b[2]) // 2
        print("  %s : x %d..%d (l=%d) y %d..%d (h=%d) rgb(centre)=%s"
              % (k, b[0], b[2], b[4], b[1], b[3], b[5], px[cx, cy]))
print()

print("=== (d) trait de gravite sous le medaillon 1 ===")
# REF : trait rouge brique sous Lt. Kane, vers y 1018-1028 ; CAP : trait sous Lt. Voss vers y 1368-1382
def trait(im, x0, y0, x1, y1):
    px = im.load()
    best = None
    for y in range(y0, y1):
        n = 0
        for x in range(x0, x1):
            r, g, b = px[x, y]
            if max(r, g, b) > 60 and (abs(r - g) > 20 or abs(g - b) > 20 or abs(r - b) > 20):
                n += 1
        if best is None or n > best[1]:
            best = (y, n)
    return best


for k, w in (("REF", (140, 1008, 280, 1040)), ("CAP", (140, 1355, 280, 1395))):
    px = ims[k].load()
    y, n = trait(ims[k], *w)
    print("  %s : ligne la plus 'encree' y=%d (n=%d px colores)" % (k, y, n))
    for yy in range(w[1], w[3]):
        print("    y=%4d  rgb(x=200)=%s" % (yy, px[200, yy]))
