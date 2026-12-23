#!/usr/bin/env python3
# 06 - Pastille : cadre releve par ses QUATRE traits dores, puis encre du libelle
#      mesuree a l'interieur du cadre avec un retrait superieur a l'epaisseur du trait.
#      Statut de la carte 1 : encre ligne par ligne, fenetre arretee AVANT le cadre.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)


def dore(p):
    return p[0] > 90 and p[0] > p[2] + 40


def cadre(im, yrow, x0, x1, ycol0, ycol1):
    """gauche/droite sur la rangee yrow ; haut/bas sur la colonne du milieu du trait gauche"""
    xs = [x for x in range(x0, x1) if dore(im.getpixel((x, yrow)))]
    runs = []
    for x in xs:
        if runs and x - runs[-1][1] <= 2:
            runs[-1][1] = x
        else:
            runs.append([x, x])
    gauche, droite = runs[0], runs[-1]
    xm = (gauche[0] + gauche[1]) // 2
    ys = [y for y in range(ycol0, ycol1) if dore(im.getpixel((xm, y)))]
    return (gauche[0], ys[0], droite[1], ys[-1]), (gauche[1] - gauche[0] + 1), (droite[1] - droite[0] + 1)


print("\n=== CADRE DE LA PASTILLE (quatre traits) ===")
CAD = {}
for nom, im, yrow, ycol0, ycol1 in [("ref CE SOIR", ref, 1004, 950, 1060),
                                    ("cap EN COURS", cap, 1080, 1020, 1140)]:
    b, eg, ed = cadre(im, yrow, 790, 1010, ycol0, ycol1)
    CAD[nom] = b
    print(f"{nom:13s} cadre x[{b[0]}..{b[2]}] y[{b[1]}..{b[3]}]  "
          f"largeur={b[2]-b[0]+1} hauteur={b[3]-b[1]+1}  trait gauche={eg} px, droit={ed} px")


def ink(im, x0, x1, y0, y1, bg, T):
    cs = [x for x in range(x0, x1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for y in range(y0, y1))]
    rs = [y for y in range(y0, y1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for x in range(x0, x1))]
    return (cs[0], rs[0], cs[-1], rs[-1]) if cs and rs else None


print("\n=== LIBELLE : encre a l'interieur du cadre (retrait 7 px, > epaisseur du trait) ===")
for nom, im in [("ref CE SOIR", ref), ("cap EN COURS", cap)]:
    x0, y0, x1, y1 = CAD[nom]
    fond = im.getpixel((x0 + 10, y0 + 10))
    b = ink(im, x0 + 7, x1 - 6, y0 + 7, y1 - 6, fond, 45)
    print(f"{nom:13s} fond interieur={fond}  encre x[{b[0]}..{b[2]}] y[{b[1]}..{b[3]}] "
          f"(l={b[2]-b[0]+1} hauteur de capitale={b[3]-b[1]+1})")
    print(f"{'':13s} MARGES encre/cadre : gauche={b[0]-x0} droite={x1-b[2]} haut={b[1]-y0} bas={y1-b[3]}")

print("\n=== STATUT DE LA CARTE 1 : encre ligne par ligne (fenetre arretee avant le cadre) ===")
for nom, im, y0, y1, xmax, bg in [("ref", ref, 985, 1030, 820, (46, 33, 20)),
                                  ("cap", cap, 1040, 1115, 803, (46, 34, 22))]:
    rs = [y for y in range(y0, y1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > 22 for x in range(440, xmax))]
    lignes = []
    for y in rs:
        if lignes and y - lignes[-1][1] <= 4:
            lignes[-1][1] = y
        else:
            lignes.append([y, y])
    print(f"{nom}  {len(lignes)} ligne(s) de statut dans la carte 1 :")
    for a, z in lignes:
        cs = [x for x in range(440, xmax)
              if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > 22 for y in range(a, z + 1))]
        print(f"   y[{a}..{z}] h={z-a+1}  encre x[{cs[0]}..{cs[-1]}] largeur={cs[-1]-cs[0]+1}")

print("\n=== ARITHMETIQUE DU RETOUR A LA LIGNE ===")
L1 = 338  # largeur d'encre de la chaine sur 1 ligne : 338 px en ref ET en capture (script 04, carte 2)
for nom, sous_droite, pg in [("ref", 356, CAD["ref CE SOIR"][0]), ("cap", 355, CAD["cap EN COURS"][0])]:
    libre = pg - sous_droite
    print(f"{nom}  sous-titre finit x={sous_droite} | cadre pastille commence x={pg} | libre={libre} px "
          f"| chaine 1 ligne={L1} px -> marge {libre-L1:+d} px")
print("CONTROLE : la meme chaine tient sur 1 ligne dans les cartes 2-4 de la capture (338 px, script 04)")
