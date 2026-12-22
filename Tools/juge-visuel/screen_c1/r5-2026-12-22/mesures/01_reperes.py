#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""01 — Reperes : cerne doré du panneau, plaque de titre, filet d'or, tuiles de
compteurs, conteneur de liste, CTA, note de bas. Donne l'offset Y par PARTIE.

Controle positif : la gouttiere canonique x = 46 px (13 CSS x 3,6) doit sortir
identique en reference ET en capture (echelle X = 1,000).
Controle negatif : la hauteur totale (2102 vs 2400) DOIT differer.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))  # .../Tools/juge-visuel

IMGS = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "REF170": os.path.join(JV, "screen_c1", "reference-fraicheurs-1080x2102.png"),
    "REF155": os.path.join(JV, "screen_c1", "reference-apres-geste-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP1920": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x1920.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
    "CAP1920b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x1920.png"),
}


def est_or(p):
    r, g, b = p[0], p[1], p[2]
    return r > 120 and r - b > 45 and g > b


def est_encre(p, seuil=70):
    return max(p[0], p[1], p[2]) > seuil


def colonnes_or(im, y):
    """x des pixels dores sur la ligne y"""
    px = im.load()
    return [x for x in range(im.width) if est_or(px[x, y])]


def lignes_or(im, x, y0, y1):
    px = im.load()
    return [y for y in range(y0, y1) if est_or(px[x, y])]


def runs(vals):
    """regroupe une liste triee d'entiers en segments contigus (tolerance 1)"""
    out = []
    for v in vals:
        if out and v - out[-1][1] <= 2:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def cerne(im, nom):
    """bord dore exterieur du panneau d'ecran : premiere et derniere ligne qui
    porte un long segment dore a gauche ET a droite"""
    px = im.load()
    hauts = []
    for y in range(0, im.height):
        g = sum(1 for x in range(10, 60) if est_or(px[x, y]))
        d = sum(1 for x in range(im.width - 60, im.width - 10) if est_or(px[x, y]))
        if g > 30 and d > 30:
            hauts.append(y)
    seg = runs(hauts)
    # colonnes du cerne : sur une ligne au milieu du panneau
    ymid = (seg[0][1] + seg[-1][0]) // 2 if len(seg) >= 2 else im.height // 2
    cols = runs(colonnes_or(im, ymid))
    return seg, cols, ymid


def boite_bleue(im, y0, y1, x0=60, x1=1020, seuil=38):
    """bords clairs (bleu-gris) d'une plaque : balayage vertical au centre"""
    px = im.load()
    xs = (x0 + x1) // 2
    ys = []
    for y in range(y0, y1):
        p = px[xs, y]
        if p[2] > seuil and p[2] - p[0] > 4:
            ys.append(y)
    return runs(ys)


def filet_or_horizontal(im, y0, y1, xg=200, xd=900):
    """lignes ou > 80 % de [xg..xd] est dore"""
    px = im.load()
    larg = xd - xg
    out = []
    for y in range(y0, y1):
        n = sum(1 for x in range(xg, xd) if est_or(px[x, y]))
        if n > 0.8 * larg:
            out.append(y)
    return runs(out)


def main():
    ims = {}
    for k, p in IMGS.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):38s} {im.size} {im.mode}")
    print()

    print("== CONTROLE POSITIF : gouttiere gauche du cerne (attendu x=46) ==")
    for k in ("REF125", "CAP2400", "CAP1920"):
        seg, cols, ymid = cerne(ims[k], k)
        print(f"  {k:8s} cerne y-segments={seg}  colonnes(or) a y={ymid} -> {cols}")
    print()

    print("== CONTROLE NEGATIF : hauteurs ==")
    print("  REF125 h=%d  CAP2400 h=%d  CAP1920 h=%d (doivent differer)"
          % (ims["REF125"].height, ims["CAP2400"].height, ims["CAP1920"].height))
    print()

    print("== FILET D'OR sous la plaque de titre (epaisseur + y) ==")
    for k, y0, y1 in (("REF125", 560, 720), ("REF170", 560, 720), ("REF155", 560, 720),
                      ("CAP2400", 630, 800), ("CAP1920", 540, 700),
                      ("CAP2400b", 630, 800), ("CAP1920b", 540, 700)):
        print(f"  {k:9s} filets={filet_or_horizontal(ims[k], y0, y1)}")
    print()

    print("== PLAQUE DE TITRE : bords bleus (balayage x=540) ==")
    for k, y0, y1 in (("REF125", 455, 660), ("CAP2400", 520, 730), ("CAP1920", 410, 620)):
        print(f"  {k:9s} {boite_bleue(ims[k], y0, y1)}")
    print()

    print("== TUILES DE COMPTEURS : bords verticaux sur une ligne mediane ==")
    for k, ym in (("REF125", 736), ("REF170", 736), ("CAP2400", 806), ("CAP1920", 706)):
        im = ims[k]
        px = im.load()
        xs = [x for x in range(30, 1050) if px[x, ym][2] > 50 and px[x, ym][2] - px[x, ym][0] > 5]
        print(f"  {k:9s} y={ym} bords={runs(xs)}")
    print()

    print("== CTA : filet dore du bouton (lignes et colonnes) ==")
    for k, y0, y1 in (("REF125", 1880, 2040), ("CAP2400", 2140, 2330),
                      ("CAP1920", 1440, 1640), ("CAP2400b", 2140, 2330),
                      ("CAP1920b", 1440, 1640)):
        im = ims[k]
        f = filet_or_horizontal(im, y0, y1, 200, 900)
        ligne = (f[0][1] + f[-1][0]) // 2 if len(f) >= 2 else None
        cols = runs(colonnes_or(im, ligne)) if ligne else None
        print(f"  {k:9s} filets_h={f}  colonnes a y={ligne} -> {cols}")
    print()

    print("== CONTENEUR DE LISTE : bord bleu (balayage x=70, colonne hors cartes) ==")
    for k, y0, y1 in (("REF125", 800, 1920), ("CAP2400", 870, 2140), ("CAP1920", 770, 1460)):
        im = ims[k]
        px = im.load()
        ys = [y for y in range(y0, y1) if px[70, y][2] > 45 and px[70, y][2] - px[70, y][0] > 4]
        print(f"  {k:9s} x=70 -> {runs(ys)}")


if __name__ == "__main__":
    main()
