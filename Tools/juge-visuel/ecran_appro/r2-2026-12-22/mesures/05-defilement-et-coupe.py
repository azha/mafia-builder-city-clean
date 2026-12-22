#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Où tombe la COUPE de la liste des maillons, et ce qu'elle coupe, à chaque résolution.

Trois mesures, dans cet ordre :
 1. le bord haut de la BANDE BASSE (voix + geste) : son filet clair ;
 2. le PROFIL D'ENCRE ligne à ligne juste au-dessus — c'est lui, et lui seul, qui dit si une
    LIGNE DE TEXTE est tranchée (une ligne de titre de carte complète fait 29 px) ;
 3. les BARRES DE DÉFILEMENT (colonnes claires à droite) : la liste a la sienne, la page la
    sienne. Pour une poignée qui occupe la glissière au prorata, glissière = hauteur de la
    fenêtre et poignée = fenêtre² / contenu ⇒ fenêtre = racine(poignée × contenu).

Contrôle positif : la bande basse commence au MÊME y dans la capture haute et la capture `_bas`
de la même résolution — seule la liste a défilé.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

REC = R + "recapture-2026-12-22/"
CAS = {
    "2400": REC + "E03_Chanedappro_1080x2400.png",
    "2400_bas": REC + "E03_Chanedappro_bas_1080x2400.png",
    "1920": REC + "E03_Chanedappro_1080x1920.png",
    "1920_bas": REC + "E03_Chanedappro_bas_1080x1920.png",
}


def med_row(im, y, x0=4, x1=1076):
    px = sorted(im.crop((x0, y, x1, y + 1)).convert("L").getdata())
    return px[len(px) // 2]


def haut_bande_basse(im):
    """La bande basse a un FILET clair sur son bord haut : la médiane de ligne saute de < 25
    (fond de page) à >= 45, puis se stabilise entre 24 et 40 (le bleu de la bande)."""
    w, h = im.size
    best = None
    for y in range(h // 2, h - 60):
        if med_row(im, y - 1) < 25 and med_row(im, y) >= 45:
            if all(24 <= med_row(im, k) <= 40 for k in range(y + 10, y + 50, 10)):
                best = y
    return best


def profil(im, y0, y1, x0=150, x1=700, seuil=120):
    g = im.convert("L")
    return [(y, sum(1 for x in range(x0, x1) if g.getpixel((x, y)) > seuil)) for y in range(y0, y1)]


def colonnes_claires(im, y0, y1, xmin=1000, xmax=1079, seuil=50, mini=30):
    """plages verticales continues des colonnes claires à droite (barres de défilement)."""
    g = im.convert("L")
    out = []
    for x in range(xmin, xmax):
        ys = [y for y in range(y0, y1) if g.getpixel((x, y)) > seuil]
        if not ys:
            continue
        pl, cur = [], [ys[0]]
        for y in ys[1:]:
            if y - cur[-1] <= 2:
                cur.append(y)
            else:
                pl.append((cur[0], cur[-1]))
                cur = [y]
        pl.append((cur[0], cur[-1]))
        pl = [p for p in pl if p[1] - p[0] >= mini]
        if pl:
            out.append((x, pl))
    return out


for nom, p in CAS.items():
    im = Image.open(p).convert("RGB")
    w, h = im.size
    print(f"=== {nom} : {p.split('/')[-1]} {im.size} ===")
    yb = haut_bande_basse(im)
    print(f"  bande basse (voix + geste) : filet haut à y = {yb}  ({100.0*yb/h:.1f} % de la hauteur)")
    pr = [(y, n) for (y, n) in profil(im, yb - 40, yb) if n]
    if pr:
        print(f"  profil d'encre claire (x 150..700) au-dessus de la coupe : "
              f"{len(pr)} lignes encrées, de y={pr[0][0]} à y={pr[-1][0]}")
        print(f"      {[n for _, n in pr]}")
        print(f"  => la ligne de texte visible fait {pr[-1][0]-pr[0][0]+1} px "
              f"(une ligne de titre de carte COMPLÈTE en fait 29, cf. 2400)")
    else:
        print("  profil d'encre claire (x 150..700) au-dessus de la coupe : AUCUNE encre "
              "(la coupe ne tombe pas dans du texte)")
    print("  colonnes claires à droite (barres de défilement) :")
    for x, pl in colonnes_claires(im, 300, h - 240):
        print(f"      x={x} : {pl}")
    print()

print("=== GÉOMÉTRIE DES FENÊTRES (déduite des poignées ci-dessus) ===")
print("  2400 : poignée de liste 1337..1610 = 274 px ; glissière 1337..1796 = 460 px")
print("       => contenu de la liste = 460² / 274 = %.0f px" % (460 * 460 / 274.0))
print("  1920 : poignée de liste 1236..1335 = 100 px ; même contenu (mêmes 5 cartes)")
print("       => fenêtre = racine(100 × %.0f) = %.0f px, soit 1236..%.0f"
      % (460 * 460 / 274.0, (100 * 460 * 460 / 274.0) ** 0.5, 1236 + (100 * 460 * 460 / 274.0) ** 0.5))
print("  1920 : poignée de PAGE 583..1213 = 631 px ; glissière = fenêtre de page 583..1374 = 791 px")
print("       => contenu de page = 791² / 631 = %.0f px, soit %.0f px hors fenêtre"
      % (791 * 791 / 631.0, 791 * 791 / 631.0 - 791))
print("  recoupement : bas de la fenêtre de liste (1514) + marge basse (58 px, mesurée à 2400 :")
print("                1796 -> 1854) - haut du contenu (583) = 989 px ~ les 992 px ci-dessus.")
