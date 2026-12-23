#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Outils communs aux mesures du juge visuel ⊥ ㉚ r3.

Aucune image n'est copiée dans le dossier de sortie : les références re-rendues sont passées
en argv (dossier de travail de session) et leur sha256 est imprimé par chaque script.
Les chemins du dépôt sont construits depuis __file__ (aucun chemin de home dans le dépôt).
"""
import os, sys, hashlib
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))  # racine du dépôt client
JV = os.path.join(R, "Tools", "juge-visuel")
REF48 = os.path.join(JV, "ecran_appro", "reference-1080x2102.png")
CAP = os.path.join(JV, "recapture-2026-12-23")


def sha(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 16), b""):
            h.update(b)
    return h.hexdigest()[:16]


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"  ouvert : {os.path.basename(p)}  {im.size[0]}x{im.size[1]}  sha256 {sha(p)}…")
    return im


def mediane_fenetre(im, cx, cy, r=4):
    """Médiane par canal d'une fenêtre (2r+1)² — jamais un pixel seul (frange d'anti-crénelage)."""
    px = [im.getpixel((x, y)) for x in range(cx - r, cx + r + 1) for y in range(cy - r, cy + r + 1)]
    return tuple(sorted(c[k] for c in px)[len(px) // 2] for k in range(3))


def profil_lignes(im, x0=0, x1=None):
    """Luminance moyenne par ligne, sur la colonne [x0,x1)."""
    w, h = im.size
    x1 = x1 or w
    g = im.convert("L").crop((x0, 0, x1, h))
    d = list(g.getdata())
    n = x1 - x0
    return [sum(d[y * n:(y + 1) * n]) / n for y in range(h)]


def frontieres(prof, seuil=3.0):
    """Lignes où la luminance moyenne saute de plus de `seuil` — les grandes frontières."""
    return [y for y in range(1, len(prof)) if abs(prof[y] - prof[y - 1]) >= seuil]


def bbox_couleur(im, pred, boite=None):
    """BBox des pixels satisfaisant pred(rgb), dans `boite` (x0,y0,x1,y1)."""
    w, h = im.size
    x0, y0, x1, y1 = boite or (0, 0, w, h)
    minx, miny, maxx, maxy, n = 1 << 30, 1 << 30, -1, -1, 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(im.getpixel((x, y))):
                n += 1
                if x < minx: minx = x
                if x > maxx: maxx = x
                if y < miny: miny = y
                if y > maxy: maxy = y
    return (None if n == 0 else (minx, miny, maxx, maxy)), n


def hauteur_capitale(im, boite, fond_clair, seuil=60):
    """Hauteur d'encre (lignes qui contiennent de l'encre) dans `boite`.
    fond_clair=True ⇒ l'encre est plus sombre que le fond."""
    x0, y0, x1, y1 = boite
    g = im.convert("L")
    lignes = []
    for y in range(y0, y1):
        vals = [g.getpixel((x, y)) for x in range(x0, x1)]
        fond = sorted(vals)[len(vals) // 2]
        encre = any((fond - v) > seuil for v in vals) if fond_clair else any((v - fond) > seuil for v in vals)
        if encre:
            lignes.append(y)
    if not lignes:
        return None
    return lignes[0], lignes[-1], lignes[-1] - lignes[0] + 1


if __name__ == "__main__":
    print("module commun — pas d'exécution directe")
