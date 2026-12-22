#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Textes du bon : lignes, hauteurs de capitale, encres, contrastes.

Méthode : dans le rectangle du papier, on compte par ligne les pixels « encre » (L < papier-40)
et on groupe en lignes de texte. Pour chaque ligne : bbox de l'encre, hauteur, et médiane
des pixels les plus sombres (l'encre, pas la frange d'anti-crénelage).

Homologue strict (même texte des deux côtés) : « LE PRIX » / « le prix monte » (rouge),
« À QUOI ÇA SERT » / « pour le brindle », « Pyralin », « BON DE COMMANDE ».
Contrôle positif : la couleur du papier (239,231,214) des deux côtés (cf. 02-bon.py).
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

REF = R + "ecran_appro/reference-1080x2102.png"
CAP = R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png"
PAPIER = (239, 231, 214)


def lignes_texte(im, x0, x1, y0, y1, seuil=40, mini=6):
    g = im.convert("L")
    pap = PAPIER[1]
    rows = []
    for y in range(y0, y1):
        n = sum(1 for v in g.crop((x0, y, x1, y + 1)).getdata() if v < pap - seuil)
        rows.append((y, n))
    out, cur = [], []
    for y, n in rows:
        if n >= mini:
            cur.append(y)
        elif cur:
            out.append((cur[0], cur[-1]))
            cur = []
    if cur:
        out.append((cur[0], cur[-1]))
    return out


def encre(im, x0, y0, x1, y1, seuil=40):
    """médiane RGB des 25 % de pixels les plus sombres de la zone (= le cœur du glyphe)."""
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    px.sort(key=lambda c: c[0] + c[1] + c[2])
    k = max(1, len(px) // 20)
    sub = px[:k]
    return tuple(sorted(c[i] for c in sub)[len(sub) // 2] for i in range(3))


def bbox_encre(im, x0, y0, x1, y1, seuil=40):
    g = im.convert("L")
    pap = PAPIER[1]
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if g.getpixel((x, y)) < pap - seuil:
                xs.append(x)
                ys.append(y)
    if not xs:
        return None
    return min(xs), min(ys), max(xs), max(ys)


def lum(c):
    def f(u):
        u /= 255.0
        return u / 12.92 if u <= 0.04045 else ((u + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lum(a), lum(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


CAS = {
    "REF cadre48": (REF, 50, 1029, 643, 1227),
    "CAPTURE 2400": (CAP, 51, 1028, 713, 1128),
}

for nom, (path, x0, x1, y0, y1) in CAS.items():
    im = Image.open(path).convert("RGB")
    print(f"=== {nom} : {path.split('/')[-1]} {im.size} ===")
    xm = (x0 + x1) // 2
    for cote, a, b in (("GAUCHE (libellés)", x0 + 20, xm), ("DROITE (valeurs)", xm, x1 - 20)):
        print(f"  --- {cote} ---")
        for (ya, yb) in lignes_texte(im, a, b, y0 + 2, y1 - 2):
            bb = bbox_encre(im, a, ya, b, yb + 1)
            if bb is None:
                continue
            e = encre(im, bb[0], bb[1], bb[2] + 1, bb[3] + 1)
            print(f"    y {ya}..{yb}  h={yb-ya+1:3d}  x {bb[0]}..{bb[2]} (l={bb[2]-bb[0]+1:3d})"
                  f"  encre={e}  contraste/papier={contraste(e, PAPIER):.2f}:1")
    print()
