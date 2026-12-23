#!/usr/bin/env python3
# 07 - Titre, sous-titre, intertitre, parchemin + avatar, bandeau bas, CTA.
#      Repere : corps ref y=434, corps capture y=504 (script 01) -> OFF = +70 ; echelle X = 1,000.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)
OFF = 70


def bandes(im, x0, x1, y0, y1, bg, T, trou=6):
    """lignes d'encre (bandes de rangees contigues) + bbox de chacune"""
    rs = [y for y in range(y0, y1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for x in range(x0, x1))]
    lig = []
    for y in rs:
        if lig and y - lig[-1][1] <= trou:
            lig[-1][1] = y
        else:
            lig.append([y, y])
    out = []
    for a, z in lig:
        cs = [x for x in range(x0, x1)
              if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for y in range(a, z + 1))]
        out.append((cs[0], a, cs[-1], z))
    return out


def med(im, x0, x1, y0, y1):
    px = [im.getpixel((x, y)) for x in range(x0, x1) for y in range(y0, y1)]
    return tuple(sorted(p[c] for p in px)[len(px) // 2] for c in range(3))


def contraste(c1, c2):
    def L(c):
        s = []
        for v in c:
            v /= 255.0
            s.append(v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4)
        return 0.2126 * s[0] + 0.7152 * s[1] + 0.0722 * s[2]
    a, b = L(c1), L(c2)
    hi, lo = max(a, b), min(a, b)
    return (hi + 0.05) / (lo + 0.05)


print("\n=== BLOC DE TITRE (du haut du corps au filet separateur) ===")
for nom, im, y0, y1, bg in [("ref", ref, 434, 604, (32, 24, 15)), ("cap", cap, 504, 674, (34, 22, 13))]:
    for i, b in enumerate(bandes(im, 40, 1040, y0, y1, bg, 30)):
        base = y0
        print(f"{nom}  ligne {i}: x[{b[0]}..{b[2]}] l={b[2]-b[0]+1}  y[{b[1]}..{b[3]}] h={b[3]-b[1]+1}"
              f"  y relatif au corps : {b[1]-base}..{b[3]-base}")

print("\n=== COULEUR DES TEXTES DU BLOC DE TITRE (pixel le plus clair de la bande) ===")
for nom, im, y0, y1, bg in [("ref", ref, 455, 530, (32, 24, 15)), ("cap", cap, 525, 600, (34, 22, 13))]:
    px = [im.getpixel((x, y)) for x in range(50, 520) for y in range(y0, y1)]
    px.sort(key=lambda p: p[0] + p[1] + p[2])
    print(f"{nom}  titre : plus clair={px[-1]}  contraste/fond={contraste(px[-1], bg):.2f}:1")
for nom, im, y0, y1, bg in [("ref", ref, 535, 570, (32, 24, 15)), ("cap", cap, 605, 640, (34, 22, 13))]:
    px = [im.getpixel((x, y)) for x in range(50, 880) for y in range(y0, y1)]
    px.sort(key=lambda p: p[0] + p[1] + p[2])
    print(f"{nom}  sous-titre : plus clair={px[-1]}  contraste/fond={contraste(px[-1], bg):.2f}:1")

print("\n=== PARCHEMIN : bbox, fond, cercle de l'avatar ===")
for nom, im, y0, y1 in [("ref", ref, 630, 860), ("cap", cap, 700, 930)]:
    ys = [y for y in range(y0, y1) if im.getpixel((540, y))[0] > 200]
    xs = [x for x in range(0, 1080) if im.getpixel((x, (ys[0] + ys[-1]) // 2))[0] > 200]
    print(f"{nom}  parchemin x[{xs[0]}..{xs[-1]}] l={xs[-1]-xs[0]+1}  y[{ys[0]}..{ys[-1]}] h={ys[-1]-ys[0]+1}"
          f"  fond={med(im, 600, 700, ys[0]+20, ys[0]+60)}")
    # cercle : pixels plus sombres que le parchemin dans la zone de gauche
    fond = (242, 236, 224)
    cs = [x for x in range(80, 300)
          if any(abs(im.getpixel((x, y))[0] - fond[0]) > 14 for y in range(ys[0] + 5, ys[-1] - 5))]
    rs = [y for y in range(ys[0] + 2, ys[-1] - 2)
          if any(abs(im.getpixel((x, y))[0] - fond[0]) > 14 for x in range(80, 300))]
    print(f"{nom}  cercle avatar x[{cs[0]}..{cs[-1]}] diam={cs[-1]-cs[0]+1}  y[{rs[0]}..{rs[-1]}] diam={rs[-1]-rs[0]+1}"
          f"  fond du cercle={med(im, (cs[0]+cs[-1])//2-6, (cs[0]+cs[-1])//2+6, rs[0]+8, rs[0]+16)}")

print("\n=== SILHOUETTE DANS L'AVATAR : profil de largeur de l'encre, rangee par rangee ===")
# encre = plus sombre que le disque de l'avatar
for nom, im, cy0, cy1, cx0, cx1, disque in [("ref", ref, 686, 800, 90, 215, None),
                                            ("cap", cap, 757, 871, 92, 217, None)]:
    d = med(im, cx0 + 55, cx0 + 67, cy0 + 8, cy0 + 16)
    print(f"{nom}  disque={d}")
    for y in range(cy0 + 10, cy1 - 4, 8):
        xs = [x for x in range(cx0, cx1) if abs(im.getpixel((x, y))[0] - d[0]) > 12]
        if xs:
            print(f"   y={y - cy0:3d}  encre x[{xs[0]-cx0:3d}..{xs[-1]-cx0:3d}] largeur={xs[-1]-xs[0]+1:3d}"
                  f"  segments={len([1 for i in range(1, len(xs)) if xs[i]-xs[i-1] > 3]) + 1}")
        else:
            print(f"   y={y - cy0:3d}  (pas d'encre)")

print("\n=== INTERTITRE 'LES QUATRE FAMILLES DE BRENNAR' ===")
for nom, im, y0, y1, bg in [("ref", ref, 860, 910, (32, 24, 15)), ("cap", cap, 930, 985, (34, 22, 13))]:
    for b in bandes(im, 40, 1040, y0, y1, bg, 30):
        print(f"{nom}  x[{b[0]}..{b[2]}] l={b[2]-b[0]+1}  y[{b[1]}..{b[3]}] hauteur de capitale={b[3]-b[1]+1}")

print("\n=== BANDEAU BAS ET CTA ===")
for nom, im, bandy, bg in [("ref", ref, (1780, 2102), None), ("cap", cap, (1893, 2152), None)]:
    y0, y1 = bandy
    print(f"{nom}  bandeau y[{y0}..{y1}] hauteur={y1-y0}  fond={med(im, 300, 800, y0+20, y0+34)}")
# CTA : cadre dore
for nom, im, yrow, ycol0, ycol1 in [("ref", ref, 1990, 1900, 2080), ("cap", cap, 2045, 1960, 2140)]:
    xs = [x for x in range(0, 1080) if im.getpixel((x, yrow))[0] > 70 and im.getpixel((x, yrow))[0] > im.getpixel((x, yrow))[2] + 25]
    runs = []
    for x in xs:
        if runs and x - runs[-1][1] <= 3:
            runs[-1][1] = x
        else:
            runs.append([x, x])
    xm = (runs[0][0] + runs[0][1]) // 2
    ys = [y for y in range(ycol0, ycol1) if im.getpixel((xm, y))[0] > 70 and im.getpixel((xm, y))[0] > im.getpixel((xm, y))[2] + 25]
    print(f"{nom}  CTA cadre x[{runs[0][0]}..{runs[-1][1]}] l={runs[-1][1]-runs[0][0]+1}"
          f"  y[{ys[0]}..{ys[-1]}] h={ys[-1]-ys[0]+1}  trait={runs[0][1]-runs[0][0]+1} px"
          f"  fond interieur={med(im, 600, 700, ys[0]+12, ys[0]+28)}")
