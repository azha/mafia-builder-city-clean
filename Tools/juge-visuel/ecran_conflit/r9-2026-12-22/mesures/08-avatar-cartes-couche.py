#!/usr/bin/env python3
# 08 - Avatar (silhouette seule, a l'interieur du disque), cartes 2-4, couche globale.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)

PARCH = (242, 236, 224)


def med(im, x0, x1, y0, y1):
    px = [im.getpixel((x, y)) for x in range(x0, x1) for y in range(y0, y1)]
    return tuple(sorted(p[c] for p in px)[len(px) // 2] for c in range(3))


print("\n=== DISQUE DE L'AVATAR : extension horizontale (rangee du centre) ===")
DISQ = {}
for nom, im, ytop, ybot in [("ref", ref, 679, 800), ("cap", cap, 750, 871)]:
    yc = (ytop + ybot) // 2
    xs = [x for x in range(70, 245) if abs(im.getpixel((x, yc))[0] - PARCH[0]) > 14]
    DISQ[nom] = (xs[0], ytop, xs[-1], ybot)
    print(f"{nom}  disque x[{xs[0]}..{xs[-1]}] diam_x={xs[-1]-xs[0]+1}  y[{ytop}..{ybot}] diam_y={ybot-ytop+1}"
          f"  teinte du disque={med(im, xs[0]+10, xs[0]+26, ytop+8, ytop+20)}")

print("\n=== SILHOUETTE : encre plus sombre que le disque, DANS le disque (retrait 6 px) ===")
for nom, im in [("ref", ref), ("cap", cap)]:
    x0, y0, x1, y1 = DISQ[nom]
    d = med(im, x0 + 10, x0 + 26, y0 + 8, y0 + 20)
    cx, cy, r = (x0 + x1) / 2.0, (y0 + y1) / 2.0, (x1 - x0) / 2.0 - 6
    lignes = []
    for yy in range(y0 + 2, y1 - 1):
        xs = []
        for xx in range(x0 + 2, x1 - 1):
            if (xx - cx) ** 2 + (yy - cy) ** 2 > r * r:
                continue
            if d[0] - im.getpixel((xx, yy))[0] > 10:
                xs.append(xx)
        if xs:
            runs = 1
            for i in range(1, len(xs)):
                if xs[i] - xs[i - 1] > 3:
                    runs += 1
            lignes.append((yy - y0, xs[0] - x0, xs[-1] - x0, len(xs), runs))
    print(f"{nom}  disque={d}  rangees avec silhouette : {lignes[0][0]} a {lignes[-1][0]}")
    for L in lignes[::6]:
        print(f"   y={L[0]:3d}  x[{L[1]:3d}..{L[2]:3d}]  px d'encre={L[3]:3d}  morceaux={L[4]}")
    tot = sum(L[3] for L in lignes)
    print(f"{nom}  AIRE de la silhouette = {tot} px ; largeur max = {max(L[2]-L[1]+1 for L in lignes)} px")
    # y ou la silhouette se scinde en 2 morceaux (cou degage) :
    sc = [L[0] for L in lignes if L[4] >= 2]
    print(f"{nom}  rangees en 2+ morceaux (tete detachee des epaules) : {len(sc)} "
          f"({'de y=%d a y=%d' % (sc[0], sc[-1]) if sc else 'aucune'})")

print("\n=== CARTES 2 A 4 : bords, fond, trait ===")
CARTES = {"ref": [(1105, 1269), (1287, 1451), (1469, 1634)],
          "cap": [(1177, 1339), (1357, 1519), (1537, 1699)]}
for nom, im in [("ref", ref), ("cap", cap)]:
    for i, (yt, yb) in enumerate(CARTES[nom], start=2):
        yc = (yt + yb) // 2
        fond_panneau = med(im, 10, 40, yc - 10, yc + 10)
        xs = [x for x in range(0, 1080)
              if max(abs(im.getpixel((x, yc))[k] - fond_panneau[k]) for k in range(3)) > 7]
        trait = [y for y in range(yt - 6, yt + 8)
                 if max(abs(im.getpixel((540, y))[k] - fond_panneau[k]) for k in range(3)) > 18]
        print(f"{nom} carte{i}  x[{xs[0]}..{xs[-1]}] l={xs[-1]-xs[0]+1}  y[{yt}..{yb}] h={yb-yt+1}"
              f"  fond carte={med(im, 700, 780, yc-14, yc+14)}  trait haut={med(im, 500, 580, trait[0], trait[-1]+1)}"
              f" ({len(trait)} px)  fond panneau={fond_panneau}")

print("\n=== COUCHE GLOBALE sur le CORPS (ref y434-1780 ; cap y504-1893) ===")
for nom, im, y0, y1 in [("ref", ref, 434, 1780), ("cap", cap, 504, 1893)]:
    px = [im.getpixel((x, y)) for y in range(y0, y1, 3) for x in range(0, 1080, 3)]
    lum = [0.299 * p[0] + 0.587 * p[1] + 0.114 * p[2] for p in px]
    moy = sum(lum) / len(lum)
    encre = sum(1 for v in lum if v > 60) / float(len(lum))
    q = {}
    for p in px:
        k = (p[0] // 24, p[1] // 24, p[2] // 24)
        q[k] = q.get(k, 0) + 1
    top = sorted(q.items(), key=lambda kv: -kv[1])[:6]
    print(f"{nom}  luminance moyenne={moy:.2f}  part d'encre (lum>60)={100*encre:.2f} %  n={len(px)}")
    for k, v in top:
        print(f"   seau RGB ~({k[0]*24+12},{k[1]*24+12},{k[2]*24+12})  {100.0*v/len(px):.2f} %")
