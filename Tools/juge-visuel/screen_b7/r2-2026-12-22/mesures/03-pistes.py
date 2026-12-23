#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Les trois colonnes .pi : bbox, crans (hauteur, ecart, couleur mediane),
presence d'une sous-ligne (.cle) sous le libelle.
Controle positif : les crans ETEINTS doivent valoir #2a3648 (42,54,72) des deux cotes.
Controle negatif : le cran ALLUME de la colonne 2 est orange (#ff9e3d) et doit etre
                   distingue du cran eteint par le meme instrument."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAP = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Pistes_1080x2400.png")


def med(px, x0, x1, y0, y1):
    vals = [[], [], []]
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            c = px[x, y]
            for i in range(3):
                vals[i].append(c[i])
    return tuple(sorted(v)[len(v) // 2] for v in vals)


def bandes(px, x, y0, y1, fond=(13, 15, 16), tol=14):
    """Segments verticaux ou le pixel differe nettement du fond de la colonne."""
    out, deb = [], None
    for y in range(y0, y1):
        c = px[x, y]
        diff = max(abs(c[i] - fond[i]) for i in range(3)) > tol
        if diff and deb is None:
            deb = y
        elif not diff and deb is not None:
            out.append((deb, y - 1))
            deb = None
    if deb is not None:
        out.append((deb, y1 - 1))
    return out


def encre_lignes(px, x0, x1, y0, y1, seuil=96):
    """Lignes qui portent de l'encre claire (texte) : >=2 px de luminance > seuil."""
    out = []
    for y in range(y0, y1):
        n = 0
        for x in range(x0, x1):
            c = px[x, y]
            if (c[0] * 299 + c[1] * 587 + c[2] * 114) // 1000 > seuil:
                n += 1
        if n >= 2:
            out.append(y)
    # regroupe
    grp, deb, prev = [], None, None
    for y in out:
        if deb is None:
            deb = y
        elif y - prev > 6:
            grp.append((deb, prev))
            deb = y
        prev = y
    if deb is not None:
        grp.append((deb, prev))
    return grp


def analyse(path, nom, cols, ytop, ybot):
    im = Image.open(path).convert("RGB")
    print("== %s  taille=%s" % (nom, im.size))
    px = im.load()
    for i, (x0, x1) in enumerate(cols, 1):
        xc = (x0 + x1) // 2
        b = [s for s in bandes(px, xc, ytop, ybot) if s[1] - s[0] >= 10]
        print("  colonne %d  x=[%d..%d] (%.1f..%.1f CSS)" % (i, x0, x1, x0 / 3.6, x1 / 3.6))
        for (a, z) in b[:8]:
            c = med(px, xc - 30, xc + 30, a + 4, z - 4) if z - a > 10 else None
            print("     bande y=%d..%d  h=%d px (%.2f CSS)  mediane=%s" %
                  (a, z, z - a + 1, (z - a + 1) / 3.6, c))
        lignes = encre_lignes(px, x0 + 6, x1 - 6, ytop, ybot)
        print("     lignes d'encre claire (texte) :",
              [(a, z, "h=%d" % (z - a + 1)) for a, z in lignes])
    print()


print("### REFERENCE cadre 131 ###")
analyse(REF, "reference-1080x2102.png",
        [(84, 372), (396, 684), (708, 996)], 960, 1235)
print("### CAPTURE Pistes 1080x2400 ###")
analyse(CAP, "E12_Dossier_Pistes_1080x2400.png",
        [(80, 372), (396, 686), (708, 1000)], 1060, 1300)
