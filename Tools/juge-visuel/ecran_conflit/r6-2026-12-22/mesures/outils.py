#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Boîte à outils commune des mesures r6 (PIL seul, numpy absent de la machine)."""
import os
from PIL import Image

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
REF = os.path.join(BASE, "ecran_conflit/reference-1080x2102.png")
REF64 = os.path.join(BASE, "ecran_conflit/reference-manque-1080x2102.png")
CAP24 = os.path.join(BASE, "planches-client2-2026-12-22/planche_le_conflit_design_system_1080x2400.png")
CAP19 = os.path.join(BASE, "planches-client2-2026-12-22/planche_le_conflit_design_system_1080x1920.png")
CAP19B = os.path.join(BASE, "planches-client2-2026-12-22/planche_le_conflit_design_system_1080x1920_bas.png")


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"  ouvert {im.size[0]}x{im.size[1]}  {os.path.basename(p)}")
    return im


def mediane(im, x0, y0, x1, y1):
    """Médiane par canal d'une fenêtre (aplat) — jamais un seul pixel."""
    px = im.load()
    R, G, B = [], [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            r, g, b = px[x, y]
            R.append(r); G.append(g); B.append(b)
    def m(L):
        L = sorted(L); n = len(L)
        return L[n // 2] if n % 2 else (L[n // 2 - 1] + L[n // 2]) // 2
    return (m(R), m(G), m(B)), len(R)


def lum(c):
    """Luminance relative sRGB (WCAG)."""
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lum(a), lum(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


def profil_lignes(im, x0, x1):
    """Pour chaque y : moyenne de luminance de la bande [x0,x1)."""
    px = im.load()
    out = []
    n = x1 - x0
    for y in range(im.size[1]):
        s = 0
        for x in range(x0, x1):
            r, g, b = px[x, y]
            s += r + g + b
        out.append(s / (3.0 * n))
    return out


def frontieres(prof, seuil=4.0):
    """Les y où la moyenne de ligne saute de plus de `seuil`."""
    out = []
    for y in range(1, len(prof)):
        d = prof[y] - prof[y - 1]
        if abs(d) >= seuil:
            out.append((y, round(prof[y - 1], 1), round(prof[y], 1), round(d, 1)))
    return out


def encre_bbox(im, x0, y0, x1, y1, test):
    """bbox de l'ENCRE (pixels passant `test`) dans la fenêtre — jamais un rect supposé."""
    px = im.load()
    xa = ya = 10 ** 9; xb = yb = -1; n = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if test(px[x, y]):
                n += 1
                if x < xa: xa = x
                if x > xb: xb = x
                if y < ya: ya = y
                if y > yb: yb = y
    if n == 0:
        return None, 0
    return (xa, ya, xb, yb), n


def colonnes_encre(im, x0, y0, x1, y1, test):
    """Pour chaque x : nombre de pixels d'encre — sert au suivi de glyphes / tracking."""
    px = im.load()
    return [sum(1 for y in range(y0, y1) if test(px[x, y])) for x in range(x0, x1)]


def lignes_encre(im, x0, y0, x1, y1, test):
    px = im.load()
    return [sum(1 for x in range(x0, x1) if test(px[x, y])) for y in range(y0, y1)]
