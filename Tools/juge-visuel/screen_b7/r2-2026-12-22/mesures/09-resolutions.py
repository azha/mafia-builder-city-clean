#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""1920 vs 2400 : l'ordre de lecture tient-il, rien de coupe, rien hors du cerne ?
On compare les BLOCS (groupes de lignes portant de l'encre) entre les deux hauteurs
et on verifie que toute encre de l'ecran reste entre les deux montants dores du cerne.
Controle positif : le nombre de blocs doit etre IDENTIQUE entre 1920 et 2400 d'un meme etat.
Controle negatif : les positions absolues doivent, elles, differer (hauteurs differentes)."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

D = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/")


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


def montants(px, H):
    g = [y for y in range(H) if abs(px[19, y][0] - 176) < 10 and abs(px[19, y][1] - 141) < 10]
    return (g[0], g[-1]) if g else None


def blocs(px, W, y0, y1, seuil=72, mini=14):
    ys = []
    for y in range(y0, y1):
        n = sum(1 for x in range(30, W - 30, 2) if lum(px[x, y]) > seuil)
        if n >= mini:
            ys.append(y)
    out, deb, prev = [], None, None
    for y in ys:
        if deb is None:
            deb = y
        elif y - prev > 10:
            out.append((deb, prev))
            deb = y
        prev = y
    if deb is not None:
        out.append((deb, prev))
    return out


def hors_cerne(px, y0, y1, xg=18, xd=1061, seuil=88):
    """encre de l'ecran a GAUCHE du montant gauche ou a DROITE du montant droit"""
    n = 0
    for y in range(y0, y1):
        for x in list(range(0, xg)) + list(range(xd + 1, 1080)):
            if lum(px[x, y]) > seuil:
                n += 1
    return n


for etat in ("Vide", "Pistes", "Acteurs"):
    print("### %s ###" % etat)
    ref = None
    for r in (2400, 1920):
        p = D + "E12_Dossier_%s_1080x%d.png" % (etat, r)
        im = Image.open(p).convert("RGB")
        px = im.load()
        W, H = im.size
        m = montants(px, H)
        b = blocs(px, W, m[0], m[1])
        print("  %-5d %s  cerne y=%s  %d blocs d'encre ; hors-cerne=%d px"
              % (r, im.size, m, len(b), hors_cerne(px, m[0], m[1])))
        print("        blocs (debut..fin, en %% de la hauteur du cerne) :",
              ["%.1f-%.1f" % (100.0 * (a - m[0]) / (m[1] - m[0]),
                              100.0 * (z - m[0]) / (m[1] - m[0])) for a, z in b])
        if ref is None:
            ref = len(b)
        else:
            print("        CONTROLE : %d blocs a 2400 vs %d a 1920 -> %s"
                  % (ref, len(b), "IDENTIQUE" if ref == len(b) else "DIFFERENT"))
    print()
