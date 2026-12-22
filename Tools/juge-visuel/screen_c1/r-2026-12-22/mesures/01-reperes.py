#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Temps 1+2 — reperes structurels, reference vs captures.

Repere maitre : le LAITON `.jrn6 .cerne` rgb(176,141,62) — le dossier le situe a
y 452-454 et 2076-2078 de la reference ; le script le retrouve lui-meme.

CONTROLE POSITIF  : la teinte laiton, lue au meme endroit des deux cotes, doit etre identique.
CONTROLE NEGATIF  : la hauteur du bloc compteurs, dont on SAIT (1920 vs 2400) qu'elle est fixe,
                    doit differer de la reference si l'instrument discrimine.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_mes import ouvrir, lignes_pleines, groupes, mediane_fenetre

J = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF = J + "screen_c1/reference-1080x2102.png"
C24 = J + "planches-client2-2026-12-22/E01_Journal_1080x2400.png"
C19 = J + "planches-client2-2026-12-22/E01_Journal_1080x1920.png"
B24 = J + "planches-client2-2026-12-22/E01_Journal_bas_1080x2400.png"

OR = (176, 141, 62)      # .cerne / regle / bord du CTA
BORD = (42, 54, 72)      # bord des plaques et panneaux

def regles_or(p, y0, y1):
    im = ouvrir(p)
    ys = [y for y, _ in lignes_pleines(im, OR, 40, 100, 980, y0, y1, 0.9)]
    g = groupes(ys)
    print(f"    regles OR pleine largeur : {len(g)}")
    for a, b in g:
        print(f"      y {a}-{b}  ({b-a+1} px)")
    return g

def bords_v(p, y, x0=0, x1=1080):
    """bords verticaux (laiton + bords de plaque) rencontres sur la ligne y."""
    im = ouvrir(p); px = im.load()
    out = []
    for x in range(x0, x1):
        c = px[x, y]
        kind = "OR" if all(abs(c[k]-OR[k]) <= 40 for k in range(3)) else (
               "BORD" if all(abs(c[k]-BORD[k]) <= 14 for k in range(3)) else None)
        if kind:
            if out and out[-1][2] == kind and x - out[-1][1] <= 1: out[-1][1] = x
            else: out.append([x, x, kind])
    for a, b, k in out:
        print(f"      x {a}-{b}  ({b-a+1} px)  {k}")
    return out

print("=" * 78)
print("A. REGLES OR PLEINE LARGEUR (le .cerne haut/bas, la regle de l'enseigne, le CTA)")
print("-- REFERENCE (cadre 125) --");      gr = regles_or(REF, 400, 2102)
print("-- CAPTURE 1080x2400 --");          g24 = regles_or(C24, 400, 2400)
print("-- CAPTURE 1080x1920 --");          g19 = regles_or(C19, 350, 1920)
print()
print("=" * 78)
print("B. BORDS VERTICAUX sur la ligne des COMPTEURS")
print("-- REFERENCE  y=735 --");  bref = bords_v(REF, 735)
print("-- CAPTURE 2400  y=835 --"); b24 = bords_v(C24, 835)
print("-- CAPTURE 1920  y=735 --"); b19 = bords_v(C19, 735)
print()
print("=" * 78)
print("C. BORDS VERTICAUX sur la ligne du CTA (bord haut)")
print("-- REFERENCE  y=1903 --");  bords_v(REF, 1903)
print("-- CAPTURE 2400  y=1929 --"); bords_v(C24, 1929)
print("-- CAPTURE 1920  y=1449 --"); bords_v(C19, 1449)
print()
print("=" * 78)
print("D. CONTROLE POSITIF — teinte du laiton, mediane 13x13 au coeur d'une regle")
im = ouvrir(REF); print("    REFERENCE  regle de l'enseigne y=643 x=540 :", mediane_fenetre(im, 540, 643, 2))
im = ouvrir(C24); print("    CAPTURE24  regle de l'enseigne y=719 x=540 :", mediane_fenetre(im, 540, 719, 2))
im = ouvrir(C19); print("    CAPTURE19  regle de l'enseigne y=619 x=540 :", mediane_fenetre(im, 540, 619, 2))
print()
print("=" * 78)
print("E. LAITON BAS — la regle qui FERME le cadre existe-t-elle sous le CTA ?")
for nom, p, y0, y1 in [("REFERENCE", REF, 2000, 2102), ("CAPTURE24", C24, 2030, 2400),
                       ("CAPTURE19", C19, 1550, 1920), ("CAPTURE24_bas", B24, 2030, 2400)]:
    im = ouvrir(p)
    ys = [y for y, _ in lignes_pleines(im, OR, 40, 100, 980, y0, y1, 0.9)]
    print(f"    {nom} : regles OR pleine largeur sous le CTA -> {groupes(ys) if ys else 'AUCUNE'}")
