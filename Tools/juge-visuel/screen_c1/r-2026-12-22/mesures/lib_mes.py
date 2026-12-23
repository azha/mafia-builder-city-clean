#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Boite a outils des mesures du juge visuel ⊥ — screen_c1 — r-2026-12-22.
Aucune mesure ici : seulement des primitives. Chaque script appelant imprime
la taille des images qu'il ouvre (ouvrir() le fait).
"""
from PIL import Image

def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    [ouvre] {p}  ->  {im.size[0]}x{im.size[1]}")
    return im

def proche(c, cible, tol):
    return all(abs(c[k] - cible[k]) <= tol for k in range(3))

def bbox_encre(im, boite, cible, tol):
    """bbox des px proches de `cible` dans `boite`=(x0,y0,x1,y1) exclusif."""
    px = im.load(); x0, y0, x1, y1 = boite
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if proche(px[x, y], cible, tol):
                xs.append(x); ys.append(y)
    if not xs:
        return None, 0
    return (min(xs), min(ys), max(xs), max(ys)), len(xs)

def hauteur_capitale(im, boite, cible, tol):
    b, n = bbox_encre(im, boite, cible, tol)
    return (None, 0) if b is None else (b[3] - b[1] + 1, n)

def fut_median(im, boite, cible, tol):
    """largeur de fut : mediane des longueurs de runs horizontaux d'encre."""
    px = im.load(); x0, y0, x1, y1 = boite
    runs = []
    for y in range(y0, y1):
        n = 0
        for x in range(x0, x1):
            if proche(px[x, y], cible, tol):
                n += 1
            else:
                if n: runs.append(n)
                n = 0
        if n: runs.append(n)
    if not runs: return None, 0
    runs.sort()
    return runs[len(runs) // 2], len(runs)

def mediane_fenetre(im, cx, cy, r=6):
    """mediane par canal d'une fenetre (2r+1)^2 — pour un aplat."""
    px = im.load()
    chans = [[], [], []]
    for y in range(cy - r, cy + r + 1):
        for x in range(cx - r, cx + r + 1):
            c = px[x, y]
            for k in range(3): chans[k].append(c[k])
    for k in range(3): chans[k].sort()
    m = len(chans[0]) // 2
    return tuple(chans[k][m] for k in range(3))

def lignes_pleines(im, cible, tol, x0, x1, y0, y1, part=0.5):
    """y des lignes ou > part de [x0,x1) est proche de `cible`."""
    px = im.load(); out = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if proche(px[x, y], cible, tol))
        if n > (x1 - x0) * part: out.append((y, n))
    return out

def groupes(ys, trou=2):
    """[(y0,y1)] depuis une liste de y consecutifs."""
    if not ys: return []
    out = [[ys[0], ys[0]]]
    for y in ys[1:]:
        if y - out[-1][1] <= trou: out[-1][1] = y
        else: out.append([y, y])
    return [tuple(g) for g in out]
