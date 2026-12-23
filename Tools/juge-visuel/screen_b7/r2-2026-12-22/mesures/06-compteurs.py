#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Les trois .fen (compteurs) : bbox, couleur du bord, couleur du chiffre, hauteur du bloc.
Reference CSS : .fen border 1px #2a3648 (42,54,72) ; .fen b color #7fd4d9 (127,212,217).
Controle positif : les deux premiers compteurs de la capture doivent sortir #7fd4d9,
comme la reference -> l'instrument ne derive pas.
Controle negatif : le cerne de l'ecran est #b08d3e (176,141,62), tres different."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

IMGS = [
    ("REF cadre 131", os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png"), 695, 820),
    ("CAP Pistes 2400", os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Pistes_1080x2400.png"), 770, 920),
    ("CAP Acteurs 2400", os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Acteurs_1080x2400.png"), 740, 885),
    ("CAP Vide 2400", os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Vide_1080x2400.png"), 740, 885),
]
COLS = [(48, 360), (384, 696), (720, 1032)]


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


def bord(px, x, y0, y1):
    """couleur mediane de la colonne de bord gauche du .fen"""
    v = [[], [], []]
    for y in range(y0 + 10, y1 - 10):
        c = px[x, y]
        for i in range(3):
            v[i].append(c[i])
    return tuple(sorted(a)[len(a) // 2] for a in v)


def chiffre(px, x0, x1, y0, y1):
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    lmax = max(lum(c) for c in pts)
    enc = [c for c in pts if lum(c) >= 0.80 * lmax]
    v = [sorted(c[i] for c in enc) for i in range(3)]
    return tuple(v[i][len(v[i]) // 2] for i in range(3)), len(enc)


def cadre_vertical(px, x, H, y0, y1, cible, tol=18):
    ys = [y for y in range(y0, y1) if max(abs(px[x, y][i] - cible[i]) for i in range(3)) <= tol]
    return (ys[0], ys[-1], len(ys)) if ys else None


for nom, path, ya, yb in IMGS:
    im = Image.open(path).convert("RGB")
    px = im.load()
    print("== %s  %s  taille=%s" % (nom, path.split("/")[-1], im.size))
    for i, (x0, x1) in enumerate(COLS, 1):
        # bord gauche : premier x >= x0 qui n'est pas le fond de l'ecran
        bg = bord(px, x0 + 1, ya, yb)
        bd = bord(px, x1 - 1, ya, yb)
        ch, n = chiffre(px, x0 + 40, x1 - 40, ya + 8, ya + 55)
        oros = cadre_vertical(px, x0 + 1, im.size[1], ya, yb, (176, 141, 62))
        print("   fen %d  x=%d..%d  bord_gauche=%s  bord_droit=%s  chiffre=%s (n=%d)  or sur le bord gauche=%s"
              % (i, x0, x1, bg, bd, ch, n, oros))
    print()

print("Rappel des tokens de la maquette : .fen border #2a3648 (42,54,72) ; .fen b #7fd4d9")
print("(127,212,217) ; .fen b span #8a979c (138,151,156) ; cerne #b08d3e (176,141,62).")
