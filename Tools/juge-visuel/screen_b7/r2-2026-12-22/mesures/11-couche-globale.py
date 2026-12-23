#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Couche globale : palette dominante (histogramme quantifie), luminance moyenne,
densite d'encre (part de l'aire hors fond dominant), rythme vertical (grandes frontieres).
Mesuree sur le SEUL rectangle du cerne (l'ecran), chrome exclu, et ramenee en % de la
hauteur du cerne pour etre comparable entre 2102 et 2400.
Controle positif : les deux images doivent donner le MEME fond dominant (bleu nuit tres
                   sombre, #0b1016/#0d0f10), car c'est le meme token.
Controle negatif : la densite d'encre doit DIFFERER entre l'etat Vide et l'etat Pistes."""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAPD = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22")
OR = (176, 141, 62)


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


def cerne(px, W, H):
    ys = [y for y in range(H)
          if sum(1 for x in range(120, W - 120, 5)
                 if max(abs(px[x, y][i] - OR[i]) for i in range(3)) <= 14) > 150]
    y0 = ys[0]
    xs = [x for x in (18, 19, 20, 21, 22)
          if any(max(abs(px[x, y][i] - OR[i]) for i in range(3)) <= 12
                 for y in range(y0 + 40, y0 + 200))]
    x0 = xs[0] if xs else 20
    # bas : derniere ligne ou le montant gauche est encore dore a 50 %
    yb = max(y for y in range(y0, H)
             if max(abs(px[x0, y][i] - OR[i]) for i in range(3)) <= 90)
    return x0, y0, W - 1 - x0, yb


def couche(path, nom):
    im = Image.open(path).convert("RGB")
    px = im.load()
    W, H = im.size
    x0, y0, x1, y1 = cerne(px, W, H)
    print("== %s  taille=%s  cerne=(%d,%d,%d,%d)  hauteur_cerne=%d" % (nom, im.size, x0, y0, x1, y1, y1 - y0 + 1))
    zone = im.crop((x0 + 4, y0 + 4, x1 - 3, y1 - 3))
    petit = zone.resize((zone.width // 4, zone.height // 4))
    q = petit.quantize(colors=6, method=2).convert("RGB")
    tot = q.width * q.height
    cols = sorted(q.getcolors(tot * 2), reverse=True)
    print("   palette dominante (6 teintes) :")
    for n, c in cols:
        print("      %-18s %5.1f %%" % (str(c), 100.0 * n / tot))
    pts = list(petit.getdata())
    moy = sum(lum(c) for c in pts) / len(pts)
    fondc = cols[0][1]
    encre = sum(1 for c in pts if max(abs(c[i] - fondc[i]) for i in range(3)) > 18)
    print("   luminance moyenne = %.1f / 255   densite d'encre = %.1f %% de l'aire"
          % (moy, 100.0 * encre / len(pts)))
    # rythme vertical : grandes frontieres = lignes ou la luminance moyenne saute
    prof = []
    for y in range(y0 + 4, y1 - 3, 2):
        prof.append((y, sum(lum(px[x, y]) for x in range(x0 + 8, x1 - 7, 6)) / len(range(x0 + 8, x1 - 7, 6))))
    fr = [prof[i][0] for i in range(1, len(prof)) if abs(prof[i][1] - prof[i - 1][1]) > 5]
    grp, d, p = [], None, None
    for y in fr:
        if d is None:
            d = y
        elif y - p > 16:
            grp.append((d + p) // 2)
            d = y
        p = y
    if d is not None:
        grp.append((d + p) // 2)
    print("   frontieres (%% de la hauteur du cerne) :",
          ["%.1f" % (100.0 * (y - y0) / (y1 - y0)) for y in grp])
    print()


couche(REF, "REFERENCE cadre 131")
for e in ("Vide", "Pistes", "Acteurs"):
    couche(os.path.join(CAPD, "E12_Dossier_%s_1080x2400.png" % e), "CAPTURE %s 2400" % e)
