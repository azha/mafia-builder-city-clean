#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Structure : bords #2a3648 (42,54,72) des boites .enseigne / .fen / .elast / .pann / .pi.
Toute grandeur est rendue en px CSS (ref : /3.6 ; capture : /3.6 aussi, la largeur
de l'ecran etant 1080 dans les deux cas => meme facteur horizontal).
Controle positif : la largeur du cerne (1 px CSS) doit sortir a ~3.6 px dans les deux.
Controle negatif : la hauteur totale differe (2102 vs 2400) et DOIT differer."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAP = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Pistes_1080x2400.png")
BORD = (42, 54, 72)   # #2a3648
TOL = 26


def proche(c, t, tol=TOL):
    return max(abs(c[i] - t[i]) for i in range(3)) <= tol


def runs_x(px, y, W, cible=BORD, tol=TOL, mini=8):
    out, deb = [], None
    for x in range(W):
        ok = proche(px[x, y], cible, tol)
        if ok and deb is None:
            deb = x
        elif not ok and deb is not None:
            if x - deb >= mini:
                out.append((deb, x - 1))
            deb = None
    if deb is not None and W - deb >= mini:
        out.append((deb, W - 1))
    return out


def runs_y(px, x, y0, y1, cible=BORD, tol=TOL, mini=2):
    out, deb = [], None
    for y in range(y0, y1):
        ok = proche(px[x, y], cible, tol)
        if ok and deb is None:
            deb = y
        elif not ok and deb is not None:
            if y - deb >= mini:
                out.append((deb, y - 1))
            deb = None
    if deb is not None:
        out.append((deb, y1 - 1))
    return out


def rapport(path, nom, ylignes, xcol):
    im = Image.open(path).convert("RGB")
    print("== %s  taille=%s" % (nom, im.size))
    px = im.load()
    W, H = im.size
    for y in ylignes:
        r = runs_x(px, y, W)
        print("  y=%-5d runs #2a3648 :" % y,
              [(a, b, "%.1f CSS" % ((b - a + 1) / 3.6)) for a, b in r])
    for x in xcol:
        r = runs_y(px, x, 0, H)
        print("  x=%-5d bords horizontaux :" % x, r[:30])
    print()


print("### REFERENCE (cadre 131) ###")
rapport(REF, "reference-1080x2102.png", [500, 760, 900, 1100, 1650, 1700], [540])
print("### CAPTURE Pistes 1080x2400 ###")
rapport(CAP, "E12_Dossier_Pistes_1080x2400.png", [600, 840, 1000, 1150, 1700, 1760], [540])
# controle positif CALCULE : largeur du cerne dore dans les deux images
def largeur_cerne(path, y):
    im = Image.open(path).convert("RGB")
    px = im.load()
    xs = [x for x in range(im.size[0])
          if max(abs(px[x, y][i] - (176, 141, 62)[i]) for i in range(3)) <= 14]
    return xs[0], xs[-1], xs[-1] - xs[0] + 1
a = largeur_cerne(REF, 1100)
b = largeur_cerne(CAP, 1400)
print("CONTROLE POSITIF (calcule) : cerne dore ref x=%d..%d l=%d (%.1f CSS) ; "
      "capture x=%d..%d l=%d (%.1f CSS) -> ecart %.1f %%"
      % (a[0], a[1], a[2], a[2] / 3.6, b[0], b[1], b[2], b[2] / 3.6,
         100.0 * abs(b[2] - a[2]) / a[2]))
