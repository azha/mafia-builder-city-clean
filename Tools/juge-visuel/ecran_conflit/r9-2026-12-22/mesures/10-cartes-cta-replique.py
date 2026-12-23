#!/usr/bin/env python3
# 10 - Cartes 2-4 (bords par le trait du haut), ecussons, libelle du CTA, replique.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)


def med(im, x0, x1, y0, y1):
    px = [im.getpixel((x, y)) for x in range(x0, x1) for y in range(y0, y1)]
    return tuple(sorted(p[c] for p in px)[len(px) // 2] for c in range(3))


def ink(im, x0, x1, y0, y1, bg, T):
    cs = [x for x in range(x0, x1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for y in range(y0, y1))]
    rs = [y for y in range(y0, y1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for x in range(x0, x1))]
    return (cs[0], rs[0], cs[-1], rs[-1]) if cs and rs else None


print("\n=== CARTES 2-4 : largeur relevee SUR LE TRAIT DU HAUT (61,48,36) ===")
TRAITS = {"ref": [1106, 1288, 1470], "cap": [1178, 1358, 1538]}
for nom, im in [("ref", ref), ("cap", cap)]:
    for i, y in enumerate(TRAITS[nom], start=2):
        xs = [x for x in range(0, 1080)
              if max(abs(im.getpixel((x, y))[k] - (61, 48, 36)[k]) for k in range(3)) < 14]
        print(f"{nom} carte{i}  trait haut y={y} : x[{xs[0]}..{xs[-1]}] largeur={xs[-1]-xs[0]+1}")

print("\n=== ECUSSONS DES CARTES 2-4 : bbox de l'encre sur le fond de carte ===")
ECU = {"ref": [(1105, 1269, (36, 28, 20)), (1287, 1451, (36, 28, 20)), (1469, 1634, (36, 28, 20))],
       "cap": [(1177, 1339, (34, 28, 22)), (1357, 1519, (34, 28, 22)), (1537, 1699, (34, 28, 22))]}
for nom, im in [("ref", ref), ("cap", cap)]:
    for i, (yt, yb, bg) in enumerate(ECU[nom], start=2):
        b = ink(im, 60, 220, yt + 8, yb - 8, bg, 20)
        print(f"{nom} carte{i}  ecusson x[{b[0]}..{b[2]}] l={b[2]-b[0]+1}  y[{b[1]}..{b[3]}] h={b[3]-b[1]+1}"
              f"  y relatif au haut de carte={b[1]-yt}")

print("\n=== NOMS DE FAMILLE (empattements : largeur d'encre a hauteur de capitale egale) ===")
NOMS = {"ref": [(1130, 1175), (1312, 1357), (1494, 1539)],
        "cap": [(1200, 1247), (1380, 1427), (1560, 1607)]}
BG = {"ref": (36, 28, 20), "cap": (34, 28, 22)}
for nom, im in [("ref", ref), ("cap", cap)]:
    for i, (y0, y1) in enumerate(NOMS[nom], start=2):
        b = ink(im, 200, 640, y0, y1, BG[nom], 45)
        print(f"{nom} carte{i}  nom x[{b[0]}..{b[2]}] largeur={b[2]-b[0]+1}  y[{b[1]}..{b[3]}] "
              f"hauteur de capitale={b[3]-b[1]+1}")

print("\n=== CTA : libelle de gauche et mention de droite ===")
for nom, im, y0, y1, bg in [("ref", ref, 1950, 2032, (36, 28, 17)), ("cap", cap, 2005, 2088, (34, 28, 13))]:
    g = ink(im, 70, 700, y0, y1, bg, 45)
    d = ink(im, 700, 1010, y0, y1, bg, 30)
    print(f"{nom}  libelle x[{g[0]}..{g[2]}] l={g[2]-g[0]+1} y[{g[1]}..{g[3]}] hauteur de capitale={g[3]-g[1]+1}"
          f"  couleur={med(im, g[0]+4, g[0]+16, g[1]+4, g[3]-4)}")
    print(f"{nom}  mention x[{d[0]}..{d[2]}] l={d[2]-d[0]+1} y[{d[1]}..{d[3]}] h={d[3]-d[1]+1}")

print("\n=== REPLIQUE (bandeau bas) ===")
for nom, im, y0, y1, bg in [("ref", ref, 1795, 1930, (20, 26, 33)), ("cap", cap, 1905, 1988, (22, 28, 34))]:
    rs = [y for y in range(y0, y1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > 30 for x in range(40, 1040))]
    lig = []
    for y in rs:
        if lig and y - lig[-1][1] <= 6:
            lig[-1][1] = y
        else:
            lig.append([y, y])
    print(f"{nom}  {len(lig)} ligne(s) de replique")
    for a, z in lig:
        cs = [x for x in range(40, 1040)
              if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > 30 for y in range(a, z + 1))]
        print(f"   y[{a}..{z}] h={z-a+1}  x[{cs[0]}..{cs[-1]}] largeur={cs[-1]-cs[0]+1}"
              f"  couleur={med(im, cs[0]+2, cs[0]+10, a, z+1)}")
