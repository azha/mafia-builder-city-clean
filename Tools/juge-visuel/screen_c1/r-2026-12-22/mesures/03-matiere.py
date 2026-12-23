#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Temps 3 — MATIERE : remplissages (medianes de fenetres 13x13, a >= 3 px de tout bord),
teintes (ecart B-R : la maquette est bleu nuit, on verifie que le jeu l'est aussi) et
contrastes texte/fond.

CONTROLE POSITIF : le laiton du CTA et le cyan des chiffres — deja mesures egaux en 01/02 ;
                   repris ici pour prouver que l'echantillonnage ne derive pas.
CONTROLE NEGATIF : le fond de l'ecran hors panneau (decor) — il DOIT differer, la reference
                   etant un gabarit 2102 et la capture un 2400 avec le decor de CLIENT-2.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_mes import ouvrir, mediane_fenetre

J = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF = J + "screen_c1/reference-1080x2102.png"
C24 = J + "planches-client2-2026-12-22/E01_Journal_1080x2400.png"
B24 = J + "planches-client2-2026-12-22/E01_Journal_bas_1080x2400.png"

def lum(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])

def contraste(a, b):
    la, lb = lum(a), lum(b)
    if la < lb: la, lb = lb, la
    return (la + 0.05) / (lb + 0.05)

imR, imC, imB = ouvrir(REF), ouvrir(C24), ouvrir(B24)

PAIRES = [
    # nom                              (im, x, y)  REF            (im, x, y)  JEU
    ("fond de l'enseigne",             (imR, 540, 560), (imC, 540, 700)),
    ("fond d'une boite compteur",      (imR, 120, 700), (imC, 100, 880)),
    ("fond du panneau de liste",       (imR,  65, 1600), (imC,  65, 1800)),
    ("fond d'une carte A LA UNE",      (imR, 950, 1000), (imC, 950, 1200)),
    ("fond d'une breve NON active",    (imR, 600, 1380), (imB, 600, 1440)),
    ("fond du CTA",                    (imR, 540, 1960), (imC, 540, 1995)),
    ("ecart entre deux compteurs",     (imR, 372, 700), (imC, 347, 880)),
    ("decor hors panneau (ASSUME ?)",  (imR, 540, 300), (imC, 540, 300)),
]

print("=" * 96)
print(f"{'partie':34s} {'REFERENCE':22s} {'JEU':22s} {'delta R,G,B':16s} B-R")
print("-" * 96)
for nom, (ia, xa, ya), (ib, xb, yb) in PAIRES:
    a = mediane_fenetre(ia, xa, ya); b = mediane_fenetre(ib, xb, yb)
    d = tuple(b[k] - a[k] for k in range(3))
    print(f"{nom:34s} {str(a)+f' @({xa},{ya})':22s} {str(b)+f' @({xb},{yb})':22s} "
          f"{str(d):16s} {a[2]-a[0]:+3d} -> {b[2]-b[0]:+3d}")

print()
print("CONTROLE DE DISCRIMINATION (dans la SEULE reference, deux matieres que l'oeil separe) :")
a = mediane_fenetre(imR, 950, 1000); b = mediane_fenetre(imR, 372, 700)
print(f"    fond de carte {a} vs ecart entre compteurs {b} -> delta "
      f"{tuple(b[k]-a[k] for k in range(3))}  (doit etre >> 6/255 : l'echantillonneur separe)")

def encre(im, boite):
    """couleur mediane des 10 % de px les plus clairs de la boite = l'encre d'un texte clair."""
    px = im.load(); x0, y0, x1, y1 = boite
    tous = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    tous.sort(key=lambda c: 0.2126*c[0] + 0.7152*c[1] + 0.0722*c[2])
    haut = tous[int(len(tous) * 0.93):]
    chans = [sorted(c[k] for c in haut) for k in range(3)]
    return tuple(chans[k][len(chans[k]) // 2] for k in range(3))

print()
print("=" * 96)
print("CONTRASTES  (doctrine : >= 4,5:1 petit texte, >= 3:1 grand texte)")
print("  encre = mediane des 7 % de px les plus clairs de la boite de texte ; fond = mediane 13x13 a cote")
ENCRES = [
    ("titre « Le journal »",     (imR, (306, 513, 763, 574)), (imR, 540, 560),
                                 (imC, (348, 575, 734, 635)), (imC, 540, 700)),
    ("sous-titre de l'enseigne", (imR, (300, 589, 772, 609)), (imR, 540, 560),
                                 (imC, (358, 647, 721, 667)), (imC, 540, 700)),
    ("chiffres du compteur",     (imR, (800, 701, 950, 740)), (imR, 120, 700),
                                 (imC, (810, 784, 960, 824)), (imC, 100, 880)),
    ("libelle du compteur",      (imR, (800, 757, 950, 775)), (imR, 120, 700),
                                 (imC, (810, 836, 960, 859)), (imC, 100, 880)),
    ("ligne d'aide",             (imR, (110, 2040, 980, 2064)), (imR, 65, 2052),
                                 (imC, (110, 2068, 980, 2092)), (imC, 65, 2080)),
    ("district d'une breve",     (imR, (155, 1380, 500, 1404)), (imR, 600, 1380),
                                 (imB, (145, 1448, 500, 1472)), (imB, 600, 1440)),
]
for nom, (i1, b1), (i2, x2, y2), (i3, b3), (i4, x4, y4) in ENCRES:
    e_r = encre(i1, b1); f_r = mediane_fenetre(i2, x2, y2)
    e_c = encre(i3, b3); f_c = mediane_fenetre(i4, x4, y4)
    print(f"  {nom:26s} REF {str(e_r):18s} sur {str(f_r):14s} = {contraste(e_r,f_r):5.2f}:1   "
          f"JEU {str(e_c):18s} sur {str(f_c):14s} = {contraste(e_c,f_c):5.2f}:1")
