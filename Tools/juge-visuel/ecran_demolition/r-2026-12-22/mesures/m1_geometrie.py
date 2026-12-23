#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m1 — geometrie X (marges, largeurs) + hauteurs de capitale, reference cadre 149 vs capture 2400.
Echelle : les deux images font 1080 px de large pour 300 px CSS (x3,6) => comparaison en px directe en X.
Controle negatif : la hauteur du bandeau de titre differe (titre sur 2 lignes en jeu = DONNEE).
⚠️ PERIME, remplace par m2 et m4 : (1) la sonde 'bords_x' prend le liseré du telephone dans la
reference et rend 1080 px -- lire les bords dans m2 ; (2) les fenetres du libelle CTA (41/48 px)
chevauchent les DEUX lignes du libelle -- lire les hauteurs de ligne dans m4.
Ce qui reste valable ici : les hauteurs de capitale titre / intertitre / nom de site / chiffre /
titre de carte.
"""
from PIL import Image

REF = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/reference-sites-1080x2102.png"
CAP = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E06_Dmolition_1080x2400.png"


def ouvre(p):
    im = Image.open(p).convert("RGB")
    print(f"ouvert {p.split('/')[-1]} taille={im.size[0]}x{im.size[1]}")
    return im


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


def bords_x(im, y, seuil=8):
    """premier et dernier x ou la ligne y s'ecarte du fond de panneau (echantillonne a x=20)."""
    px = im.load()
    w = im.size[0]
    fond = px[20, y]
    xs = [x for x in range(w) if max(abs(px[x, y][i] - fond[i]) for i in range(3)) >= seuil]
    return (min(xs), max(xs)) if xs else (None, None)


def span_encre(im, x0, x1, y0, y1, marge=35):
    """lignes ou il y a de l'encre CLAIRE (texte sur fond sombre) dans la fenetre."""
    px = im.load()
    fonds = [lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1, 3)]
    fond = sorted(fonds)[len(fonds) // 4]  # quartile bas = fond
    lignes = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > fond + marge)
        if n:
            lignes.append(y)
    if not lignes:
        return None
    return lignes[0], lignes[-1], lignes[-1] - lignes[0] + 1


ref, cap = ouvre(REF), ouvre(CAP)

print("\n-- bords horizontaux (x min/max de l'encre sur une ligne donnee) --")
for nom, im, y in [
    ("REF carte site 1 (bord haut y=1071)", ref, 1071),
    ("CAP carte site 1 (bord haut y=996)", cap, 996),
    ("REF carte compteur (bord haut y=644)", ref, 644),
    ("CAP carte compteur (bord haut y=758)", cap, 758),
    ("REF CTA (bord haut y=1905)", ref, 1905),
    ("CAP CTA (bord haut y=1955)", cap, 1955),
    ("REF separateur titre (y=605)", ref, 605),
    ("CAP separateur titre (y=718)", cap, 718),
]:
    a, b = bords_x(im, y)
    print(f"  {nom:44s} x=[{a},{b}]  largeur={None if a is None else b-a+1}")

print("\n-- hauteurs de capitale (span d'encre claire) --")
for nom, im, box in [
    ("REF titre 'L' ", ref, (48, 92, 460, 540)),
    ("CAP titre 'R' ", cap, (48, 92, 530, 610)),
    ("REF intertitre 'VOS 4 SITES' V", ref, (48, 76, 1000, 1050)),
    ("CAP intertitre 'VOS 5 SITES' V", cap, (48, 76, 920, 980)),
    ("REF nom de site 'I' (Imprimerie)", ref, (88, 104, 1090, 1150)),
    ("CAP nom de site 'O' (Outillage)", cap, (83, 118, 1020, 1080)),
    ("REF libelle CTA 'V' (VOIR)", ref, (97, 125, 1960, 2010)),
    ("CAP libelle CTA 'V' (VOIR)", cap, (88, 116, 1990, 2040)),
    ("REF chiffre compteur '7'", ref, (96, 130, 680, 760)),
    ("CAP chiffre compteur '0'", cap, (88, 125, 790, 870)),
    ("REF titre de carte 'C' (Ca grince)", ref, (168, 196, 680, 730)),
    ("CAP titre de carte 'C' (Ca tourne)", cap, (200, 228, 790, 840)),
]:
    r = span_encre(im, *box)
    print(f"  {nom:36s} {box} -> {r}")
