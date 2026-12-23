#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Les crans (.crans u) : nombre, hauteur, ecart, largeur, couleur mediane.
Reference CSS : 4 barres de 6 px, gap 2 px, radius 1 px  =>  21.6 px et 7.2 px a x3.6.
Controle positif : le cran ETEINT doit mesurer #2a3648 (42,54,72) dans la reference.
Controle negatif : le cran ALLUME de la colonne 2 (#ff9e3d) doit sortir different."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAP = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Pistes_1080x2400.png")
PIFOND = (17, 24, 35)   # #111823


def med(px, x0, x1, y0, y1):
    v = [[], [], []]
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            c = px[x, y]
            for i in range(3):
                v[i].append(c[i])
    return tuple(sorted(a)[len(a) // 2] for a in v)


def barres(px, xc, y0, y1, fond, tol=10):
    out, deb = [], None
    for y in range(y0, y1):
        c = px[xc, y]
        d = max(abs(c[i] - fond[i]) for i in range(3)) > tol
        if d and deb is None:
            deb = y
        elif not d and deb is not None:
            if y - deb >= 8:
                out.append((deb, y - 1))
            deb = None
    if deb is not None and y1 - deb >= 8:
        out.append((deb, y1 - 1))
    return out


def largeur(px, y, x0, x1, fond, tol=10):
    xs = [x for x in range(x0, x1) if max(abs(px[x, y][i] - fond[i]) for i in range(3)) > tol]
    return (xs[0], xs[-1]) if xs else None


def analyse(path, nom, cols, y0, y1, fond):
    im = Image.open(path).convert("RGB")
    print("== %s  taille=%s   fond .pi suppose=%s" % (nom, im.size, fond))
    px = im.load()
    for i, (x0, x1) in enumerate(cols, 1):
        xc = (x0 + x1) // 2
        bs = barres(px, xc, y0, y1, fond)
        print("  colonne %d : %d cran(s) detecte(s)" % (i, len(bs)))
        prev = None
        for (a, z) in bs:
            lg = largeur(px, (a + z) // 2, x0, x1, fond)
            c = med(px, xc - 40, xc + 40, a + 4, z - 4)
            ec = "" if prev is None else "  ecart=%d px (%.2f CSS)" % (a - prev - 1, (a - prev - 1) / 3.6)
            print("     y=%d..%d  h=%d (%.2f CSS)  x=%s  l=%s (%.2f CSS)  mediane=%s%s"
                  % (a, z, z - a + 1, (z - a + 1) / 3.6, lg,
                     (lg[1] - lg[0] + 1) if lg else 0,
                     ((lg[1] - lg[0] + 1) / 3.6) if lg else 0, c, ec))
            prev = z
    print()


print("### REFERENCE cadre 131 ###")
analyse(REF, "reference-1080x2102.png", [(90, 366), (402, 678), (714, 990)], 975, 1100, PIFOND)
print("### CAPTURE Pistes 1080x2400 ###")
analyse(CAP, "E12_Dossier_Pistes_1080x2400.png", [(90, 366), (402, 678), (714, 994)], 1075, 1200, (13, 22, 34))
