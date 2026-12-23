#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""03 — Localise les bandes de texte (profil d'encre par ligne) dans le bloc
d'en-tete et dans les temoins, pour que 04 mesure des hauteurs de capitale sur
des bandes NOMMEES et non devinees.

Controle positif : la plaque de titre et le filet d'or, deja mesures par 01
(ref y 481 / 640 ; cap2400 y 551 / 710), doivent reapparaitre aux memes y.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "REF170": os.path.join(JV, "screen_c1", "reference-fraicheurs-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
}


def runs(vals, tol=1):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def profil(im, x0, y0, x1, y1, seuil, mini=2):
    """runs de lignes qui portent au moins `mini` pixels d'encre > seuil"""
    px = im.load()
    ys = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if max(px[x, y]) > seuil)
        if n >= mini:
            ys.append(y)
    return [(a, b, b - a + 1) for a, b in runs(ys)]


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    # (nom, image, x0, y0, x1, y1, seuil)
    zones = [
        ("TITRE+SOUS-TITRE ref", "REF125", 280, 470, 800, 640, 110),
        ("TITRE+SOUS-TITRE cap", "CAP2400", 280, 540, 800, 710, 110),
        ("COMPTEURS ref", "REF125", 60, 660, 1020, 800, 110),
        ("COMPTEURS cap", "CAP2400", 60, 730, 1020, 870, 110),
        ("CARTE ref (nom+titre+quartier+puce)", "REF125", 110, 860, 980, 1190, 90),
        ("CARTE cap (nom+titre+quartier)", "CAP2400", 110, 930, 980, 1195, 90),
        ("BREVE selec ref", "REF125", 150, 1205, 980, 1310, 90),
        ("BREVE selec cap_bas", "CAP2400b", 150, 1790, 980, 1892, 90),
        ("CTA ref", "REF125", 320, 1905, 760, 1995, 110),
        ("CTA cap", "CAP2400", 320, 1967, 760, 2056, 110),
        ("NOTE ref", "REF125", 100, 2000, 990, 2070, 80),
        ("NOTE cap", "CAP2400", 100, 2060, 990, 2125, 80),
    ]
    for nom, k, x0, y0, x1, y1, s in zones:
        print(f"-- {nom}  [{k}] x{x0}..{x1} y{y0}..{y1} seuil={s}")
        for a, b, h in profil(ims[k], x0, y0, x1, y1, s):
            print(f"     y {a}..{b}  h={h}")
    print()

    print("== CONTROLE POSITIF (01) : plaque de titre + filet d'or ==")
    px = ims["REF125"].load()
    print("  REF125  x=540 y=483 ->", px[540, 483], " y=643 ->", px[540, 643])
    px = ims["CAP2400"].load()
    print("  CAP2400 x=540 y=553 ->", px[540, 553], " y=713 ->", px[540, 713])


if __name__ == "__main__":
    main()
