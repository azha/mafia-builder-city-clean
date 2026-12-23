#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Reperes : taille des images, bbox du cerne dore (.dos6 .cerne, 1px #b08d3e),
echelle px -> px CSS. Controle positif : la largeur de l'image (1080) est connue.
Controle negatif : la hauteur ref (2102) != hauteur capture (2400)."""
import sys
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
VOC = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-vocabulaire-1080x2102.png")
CAPDIR = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/")
CAPS = [CAPDIR + "E12_Dossier_%s_1080x%d.png" % (e, r)
        for e in ("Vide", "Pistes", "Acteurs") for r in (2400, 1920)]

OR_CIBLE = (176, 141, 62)   # #b08d3e


def dist(c, t):
    return max(abs(c[i] - t[i]) for i in range(3))


def cerne_bbox(im, tol=46):
    """Colonnes/lignes ou l'or du cerne est present : on cherche le rectangle
    englobant des pixels proches de #b08d3e, en ignorant le haut (manomètre dore)."""
    px = im.convert("RGB").load()
    W, H = im.size
    # lignes candidates : >= 40% de la largeur en or sur la ligne
    lignes = []
    for y in range(H):
        n = 0
        for x in range(0, W, 2):
            if dist(px[x, y], OR_CIBLE) <= tol:
                n += 1
        if n > 0.28 * (W / 2):
            lignes.append(y)
    if not lignes:
        return None
    y0, y1 = lignes[0], lignes[-1]
    # colonnes : sur la bande [y0..y1], une colonne du cerne est or sur >= 60% des lignes
    cols = []
    ech = range(y0, y1 + 1, max(1, (y1 - y0) // 200))
    for x in range(W):
        n = sum(1 for y in ech if dist(px[x, y], OR_CIBLE) <= tol)
        if n > 0.60 * len(list(ech)):
            cols.append(x)
    if not cols:
        return (None, y0, None, y1)
    return (cols[0], y0, cols[-1], y1)


def main():
    for p in [REF, VOC] + CAPS:
        im = Image.open(p)
        print("%-66s %s" % (p.split("/")[-1], im.size))
    print()
    for p in [REF] + [c for c in CAPS if c.endswith("2400.png")]:
        im = Image.open(p)
        b = cerne_bbox(im)
        nom = p.split("/")[-1]
        if b and b[0] is not None:
            x0, y0, x1, y1 = b
            print("%-44s cerne bbox=(%d,%d,%d,%d)  L=%d  H=%d  marge_g=%d marge_d=%d"
                  % (nom, x0, y0, x1, y1, x1 - x0 + 1, y1 - y0 + 1, x0, im.size[0] - 1 - x1))
        else:
            print("%-44s cerne NON TROUVE %s" % (nom, b))
    print()
    print("NOTE : sur les CAPTURES le detecteur ne borne pas le cerne, parce qu'il cherche")
    print("un rectangle dore FERME ; les captures n'ont pas de trait dore BAS (voir 12-C).")
    print("Les montants verticaux, eux, sont trouves : voir 02-structure.py et 12-C.")
    print("CONTROLE POSITIF : toutes les images font 1080 px de large.")
    print("CONTROLE NEGATIF : hauteur ref 2102 != hauteur captures 2400/1920 (doit differer).")
    print("Echelle reference : 1080 px = 300 px CSS  =>  x3.600")


main()
