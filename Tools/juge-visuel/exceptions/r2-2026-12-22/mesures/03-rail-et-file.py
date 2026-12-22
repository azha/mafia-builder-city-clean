#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""03 — Le RAIL d'or et la FILE : extension verticale, position relative aux medaillons.
Colonne temoin x=30 (REF, hors cadre .tel) et x=30 (CAP) : aucun medaillon n'y passe.
Controle positif : la couleur d'or du rail REF au centre de bande, echantillonnee a >=3 px
de tout bord, comparee a elle-meme sur deux colonnes eloignees (x=30 et x=1040).
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))   # Tools/juge-visuel
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")
CAP = os.path.join(R, "passe-complete-2026-12-22",
                   "066-screen-5-exceptions-1080x2400.png")

ims = {}
for k, p in (("REF", REF), ("CAP", CAP)):
    im = Image.open(p).convert("RGB")
    ims[k] = im
    print("%s : %s  taille=%s mode=%s" % (k, os.path.basename(p), im.size, im.mode))
print()

# Cadre .tel de la reference : 3 px de (58,67,86) a gauche et a droite -> contenu x in [3,1076]
REF_X0, REF_X1 = 3, 1076
REF_CONT_W = REF_X1 - REF_X0 + 1
print("REF contenu (hors cadre .tel 3 px) : x %d..%d, largeur %d px" % (REF_X0, REF_X1, REF_CONT_W))
print("CAP contenu : x 0..1079, largeur 1080 px")
print("echelle x CAP/REF = %.4f" % (1080.0 / REF_CONT_W))
print()


def colonne(im, x, y0, y1, pas=2):
    px = im.load()
    out = []
    for y in range(y0, y1, pas):
        out.append((y, px[x, y]))
    return out


def bande_or(im, x, y0, y1):
    """Retourne (ydeb, yfin) de la plus longue plage ou R>2.2*B et R>60 (or/brun chaud)."""
    px = im.load()
    best = None
    cur = None
    for y in range(y0, y1):
        r, g, b = px[x, y]
        chaud = (r > 60 and b > 0 and r > 2.2 * b)
        if chaud:
            if cur is None:
                cur = y
        else:
            if cur is not None:
                if best is None or (y - cur) > (best[1] - best[0]):
                    best = (cur, y - 1)
                cur = None
    if cur is not None and (best is None or (y1 - cur) > (best[1] - best[0])):
        best = (cur, y1 - 1)
    return best


print("=== RAIL : plus longue plage 'chaude' (R > 2,2*B, R > 60) par colonne temoin ===")
for k, (y0, y1) in (("REF", (600, 1200)), ("CAP", (1100, 1700))):
    for x in (30, 540, 1040):
        b = bande_or(ims[k], x, y0, y1)
        if b:
            print("%s x=%4d : y %d..%d  hauteur %d px   centre y=%d  rgb(centre)=%s"
                  % (k, x, b[0], b[1], b[1] - b[0] + 1, (b[0] + b[1]) // 2,
                     ims[k].load()[x, (b[0] + b[1]) // 2]))
        else:
            print("%s x=%4d : aucune plage chaude" % (k, x))
print()

print("=== CONTROLE POSITIF : or du rail REF, mediane 9x9 au centre, deux colonnes eloignees ===")


def mediane(im, cx, cy, n=9):
    px = im.load()
    vals = [[], [], []]
    h = n // 2
    for dx in range(-h, h + 1):
        for dy in range(-h, h + 1):
            c = px[cx + dx, cy + dy]
            for i in range(3):
                vals[i].append(c[i])
    return tuple(sorted(v)[len(v) // 2] for v in vals)


for x in (30, 1040):
    print("REF mediane(x=%d, y=945) = %s" % (x, mediane(ims["REF"], x, 945)))
print()

print("=== Profil vertical fin, colonne temoin x=30 ===")
print("--- REF y 690..1060 pas 6 ---")
for y, c in colonne(ims["REF"], 30, 690, 1060, 6):
    print("  y=%4d %s" % (y, c))
print("--- CAP y 1240..1620 pas 6 ---")
for y, c in colonne(ims["CAP"], 30, 1240, 1620, 6):
    print("  y=%4d %s" % (y, c))
