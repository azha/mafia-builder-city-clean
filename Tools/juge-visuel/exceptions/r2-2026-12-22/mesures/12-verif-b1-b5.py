#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""12 — verification de deux affirmations avant de les ecrire :
  (B1) chevauchement medaillon/rail, mesure LISERE contre LISERE (homologues stricts)
  (B5) y a-t-il une 2e ligne de legende sous le nom, dans la capture ?
Controle positif : le rail et le lisere sont relus ici depuis les memes fichiers (tailles imprimees).
"""
import os
from PIL import Image
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))   # Tools/juge-visuel
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")
CAP = os.path.join(R, "passe-complete-2026-12-22", "066-screen-5-exceptions-1080x2400.png")
ims = {}
for k, p in (("REF", REF), ("CAP", CAP)):
    im = Image.open(p).convert("RGB"); ims[k] = im
    print("%s : %s taille=%s" % (k, os.path.basename(p), im.size))
print()
def lum(c): return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
print("=== (B1) lisere d'or du medaillon 1 vs rail, homologues stricts ===")
for k, (xc, y0, y1, rail) in (("REF", (208, 795, 1015, (923, 993))),
                              ("CAP", (205, 1140, 1400, (1462, 1552)))):
    px = ims[k].load()
    ys = [y for y in range(y0, y1) if px[xc, y][0] > 150 and px[xc, y][0]-px[xc, y][2] >= 90]
    haut, bas = ys[0], ys[-1]
    print("  %s : lisere y %d..%d (hauteur %d) ; rail y %d..%d"
          % (k, haut, bas, bas-haut+1, rail[0], rail[1]))
    print("      bas du lisere - haut du rail = %+d px (positif = le medaillon repose SUR le rail)"
          % (bas - rail[0]))
print()
print("=== (B1bis) trait de gravite vs rail ===")
print("  REF trait y 1021..1030 ; rail 923..993 -> le trait est %d px SOUS le bas du rail" % (1021-993))
print("  CAP trait y 1369..1379 ; rail 1462..1552 -> le trait est %d px AU-DESSUS du haut du rail" % (1462-1379))
print()
print("=== (B5) y a-t-il une 2e ligne de texte sous le nom, dans la CAPTURE ? ===")
px = ims["CAP"].load()
for y in range(1390, 1465, 3):
    n = sum(1 for x in range(20, 400) if lum(px[x, y]) > 110)
    print("  CAP y=%4d : %3d px clairs (x 20..400)" % (y, n))
print()
print("  --- meme question cote REFERENCE, sous le nom (y 1075..1160) ---")
px = ims["REF"].load()
for y in range(1075, 1165, 5):
    n = sum(1 for x in range(20, 400) if lum(px[x, y]) > 110)
    print("  REF y=%4d : %3d px clairs (x 20..400)" % (y, n))
