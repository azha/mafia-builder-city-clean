#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Temps 3 — la LUEUR des compteurs : la reference pose un halo autour des chiffres
(gradient dans la boite) ; on le mesure par un PROFIL horizontal a hauteur des chiffres,
hors encre, puis par un profil vertical au centre de la boite.

CONTROLE POSITIF : le profil pris dans le CTA, un aplat des deux cotes, doit etre PLAT
                   des deux cotes (amplitude <= 6/255).
CONTROLE NEGATIF : le profil de la REFERENCE dans la boite compteur doit, lui, varier
                   nettement — sinon le profil ne voit pas les gradients.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_mes import ouvrir, mediane_fenetre

J = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF = J + "screen_c1/reference-1080x2102.png"
C24 = J + "planches-client2-2026-12-22/E01_Journal_1080x2400.png"

imR, imC = ouvrir(REF), ouvrir(C24)

def profil_h(im, y, xs, r=3):
    return [(x, mediane_fenetre(im, x, y, r)) for x in xs]

def amplitude(p):
    g = [c[1] for _, c in p]
    return max(g) - min(g)

print("=" * 86)
print("A. PROFIL HORIZONTAL dans la 3e boite compteur, a hauteur des chiffres, HORS encre")
print("   REFERENCE boite x 718-1029, chiffres y 701-739 -> profil y=720")
pR = profil_h(imR, 720, [730, 750, 770, 790, 810, 960, 980, 1000, 1020])
for x, c in pR: print(f"     x={x:4d}  {c}")
print(f"   amplitude du canal V : {amplitude(pR)}/255   [C-NEG : doit etre >> 6]")
print()
print("   JEU boite x 730-1033, chiffres y 784-823 -> profil y=803")
pC = profil_h(imC, 803, [742, 762, 782, 802, 822, 962, 982, 1002, 1022])
for x, c in pC: print(f"     x={x:4d}  {c}")
print(f"   amplitude du canal V : {amplitude(pC)}/255")

print()
print("=" * 86)
print("B. PROFIL VERTICAL au centre de la 1re boite compteur (hors encre : colonne de gauche)")
print("   REFERENCE x=75, y 684..788")
pR2 = [(y, mediane_fenetre(imR, 75, y, 3)) for y in range(690, 790, 12)]
for y, c in pR2: print(f"     y={y:4d}  {c}")
print(f"   amplitude du canal V : {max(c[1] for _,c in pR2) - min(c[1] for _,c in pR2)}/255")
print("   JEU x=71, y 761..908")
pC2 = [(y, mediane_fenetre(imC, 71, y, 3)) for y in range(766, 908, 16)]
for y, c in pC2: print(f"     y={y:4d}  {c}")
print(f"   amplitude du canal V : {max(c[1] for _,c in pC2) - min(c[1] for _,c in pC2)}/255")

print()
print("=" * 86)
print("C. CONTROLE POSITIF — le meme profil dans le CTA (aplat attendu des deux cotes)")
pR3 = profil_h(imR, 1975, [120, 300, 500, 700, 900])
pC3 = profil_h(imC, 2000, [150, 330, 520, 720, 900])
print("   REFERENCE :", [c for _, c in pR3], " amplitude", amplitude(pR3))
print("   JEU       :", [c for _, c in pC3], " amplitude", amplitude(pC3))

print()
print("=" * 86)
print("D. HALO AUTOUR DES CHIFFRES — profil qui s'APPROCHE du glyphe (fenetre 3x3, hors encre)")
print("   La reference pose une lueur cyan derriere « 00 » ; mesure du fond a 60, 30, 14 et 6 px")
print("   du bord gauche du glyphe.")
def bord_glyphe(im, y, x0, x1):
    """1re colonne de CYAN (127,212,217 a 40 pres) rencontree depuis la gauche."""
    px = im.load()
    for x in range(x0, x1):
        c = px[x, y]
        if abs(c[0]-127) < 45 and abs(c[1]-212) < 45 and abs(c[2]-217) < 45:
            return x
    return None

def halo(im, y, x_glyphe, ecarts):
    return [(d, mediane_fenetre(im, x_glyphe - d, y, 1)) for d in ecarts]
gR = bord_glyphe(imR, 720, 730, 1020); gC = bord_glyphe(imC, 803, 742, 1025)
print(f"   bord gauche du glyphe : REFERENCE x={gR}   JEU x={gC}")
hR = halo(imR, 720, gR, [60, 30, 14, 6])
hC = halo(imC, 803, gC, [60, 30, 14, 6])
for d, c in hR: print(f"     REFERENCE  a -{d:2d} px du glyphe : {c}")
print(f"     -> montee du canal V : {hR[-1][1][1] - hR[0][1][1]:+d}/255")
for d, c in hC: print(f"     JEU        a -{d:2d} px du glyphe : {c}")
print(f"     -> montee du canal V : {hC[-1][1][1] - hC[0][1][1]:+d}/255")
