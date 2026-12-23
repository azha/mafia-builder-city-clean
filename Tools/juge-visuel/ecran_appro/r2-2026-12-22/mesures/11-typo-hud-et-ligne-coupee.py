#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Typographie du bandeau haut (glyphe par glyphe) et ligne de titre tranchée à 1920.

1. HUD : hauteur de capitale et largeur de chaque glyphe de l'argent et du moment du jour,
   blancs entre les lettres de « JOUR ». Les VALEURS diffèrent (donnée) ; ce qui se compare,
   c'est la TAILLE des glyphes et l'interlettrage, pas la chaîne.
2. « le prix monte » : profil d'encre ligne à ligne des deux côtés — contrôle positif de la
   méthode (la première passe, qui groupait les lignes à >= 6 px d'encre, avait coupé la
   descendante du « p » et annoncé 29 px contre 24 ; au profil, c'est 29 contre 29).
3. 1920 : profil d'encre de la 1ʳᵉ ligne de titre de carte, comparé à la même ligne entière
   à 2400.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

REF = Image.open(R + "ecran_appro/reference-1080x2102.png").convert("L")
C24 = Image.open(R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png").convert("L")
C19 = Image.open(R + "recapture-2026-12-22/E03_Chanedappro_1080x1920.png").convert("L")
print("images :", REF.size, C24.size, C19.size)


def colonnes(g, x0, x1, y0, y1, seuil=100):
    col = [any(g.getpixel((x, y)) > seuil for y in range(y0, y1)) for x in range(x0, x1)]
    out, cur = [], None
    for i, v in enumerate(col):
        if v and cur is None:
            cur = i
        elif not v and cur is not None:
            out.append((x0 + cur, x0 + i - 1))
            cur = None
    if cur is not None:
        out.append((x0 + cur, x1 - 1))
    return out


def hauteur(g, x0, x1, y0, y1, seuil=100):
    ys = [y for y in range(y0, y1) for x in range(x0, x1) if g.getpixel((x, y)) > seuil]
    return (min(ys), max(ys), max(ys) - min(ys) + 1) if ys else None


print()
print("=== 1. BANDEAU HAUT — glyphe par glyphe ===")
print("  argent :")
for nom, g, y0, y1 in (("RÉFÉRENCE « 24 850 € »", REF, 77, 118), ("JEU « 10 000 € »", C24, 70, 99)):
    runs = colonnes(g, 40, 300, y0, y1)
    h = hauteur(g, runs[0][0], runs[0][1] + 1, y0 - 10, y1 + 10)
    print(f"    {nom:24s} glyphes x = {runs}")
    print(f"    {'':24s} 1er glyphe : hauteur {h[2]} px (y {h[0]}..{h[1]}), "
          f"largeurs = {[b-a+1 for a, b in runs]}")
print("  moment du jour :")
for nom, g, x0, x1, y0, y1 in (("RÉFÉRENCE « Plein jour »", REF, 760, 1045, 76, 130),
                               ("JEU « Aube »", C24, 920, 1045, 69, 100)):
    runs = colonnes(g, x0, x1, y0, y1)
    h = hauteur(g, runs[0][0], runs[0][1] + 1, y0 - 10, y1 + 10)
    print(f"    {nom:24s} 1ʳᵉ capitale : hauteur {h[2]} px (y {h[0]}..{h[1]}), largeur "
          f"{runs[0][1]-runs[0][0]+1} px")
print("  étiquettes (interlettrage) :")
for nom, g, x0, x1, y0, y1 in (("RÉFÉRENCE « JOUR 12 »", REF, 860, 1045, 40, 66),
                               ("JEU « JOUR 1 »", C24, 930, 1045, 25, 50)):
    runs = colonnes(g, x0, x1, y0, y1)
    blancs = [runs[i + 1][0] - runs[i][1] - 1 for i in range(min(3, len(runs) - 1))]
    print(f"    {nom:24s} glyphes {runs[:4]}  blancs J-O-U-R = {blancs}")
for nom, g, x0, x1, y0, y1 in (("RÉFÉRENCE « ARGENT »", REF, 40, 330, 42, 62),
                               ("JEU « ARGENT »", C24, 40, 330, 27, 46)):
    runs = colonnes(g, x0, x1, y0, y1)
    h = hauteur(g, x0, x1, y0, y1)
    print(f"    {nom:24s} largeur totale {runs[-1][1]-runs[0][0]+1} px, hauteur {h[2]} px")

print()
print("=== 2. « le prix monte » — profil d'encre (contrôle positif de la méthode) ===")
for nom, im, y0, y1, seuil in (("RÉFÉRENCE", REF, 900, 940, 190), ("JEU", C24, 970, 1008, 190)):
    pr = [(y, sum(1 for x in range(740, 1000) if im.getpixel((x, y)) < seuil)) for y in range(y0, y1)]
    pr = [(y, n) for y, n in pr if n]
    print(f"  {nom:10s} : encre de y={pr[0][0]} à y={pr[-1][0]} = {pr[-1][0]-pr[0][0]+1} px ; "
          f"corps (lignes à > 60 px) = {sum(1 for _, n in pr if n > 60)} px")

print()
print("=== 3. 1920 : la 1ʳᵉ ligne de titre de carte est-elle tranchée ? ===")
for nom, im, y0, y1 in (("2400 — « Clés-Minute Rook — La Lisière, » entière", C24, 1440, 1482),
                        ("1920 — LA MÊME ligne, même carte, coupée      ", C19, 1340, 1380)):
    pr = [(y, sum(1 for x in range(150, 700) if im.getpixel((x, y)) > 120)) for y in range(y0, y1)]
    pr2 = [(y, n) for y, n in pr if n]
    print(f"  {nom:26s} : encre de y={pr2[0][0]} à y={pr2[-1][0]} = "
          f"{pr2[-1][0]-pr2[0][0]+1} px  ·  profil = {[n for _, n in pr2]}")
print("  => à 1920 la ligne est interrompue sans la zone basse des capitales ni les descendantes.")
