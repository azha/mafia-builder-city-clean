#!/usr/bin/env python3
# 20 - Ligne de cout de l'etat « ce qui est rentre » : une ligne dans la maquette,
#      deux lignes empilees en jeu. Fenetres elargies (le script 19 les avait trop serrees).
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"

his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
c63 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png").convert("RGB")
print("histo", his.size, " cadre63", c63.size)

for nom, im, y0, y1 in [("jeu  ", his, 1030, 1230), ("maq63", c63, 860, 980)]:
    lig = []
    for y in range(y0, y1):
        n = sum(1 for x in range(45, 1035) if im.getpixel((x, y))[0] > 95)
        if n > 2:
            if lig and y - lig[-1][1] <= 6:
                lig[-1][1] = y
            else:
                lig.append([y, y])
    out = []
    for a, z in lig:
        xs = [x for x in range(45, 1035) if any(im.getpixel((x, y))[0] > 95 for y in range(a, z + 1))]
        out.append(f"y[{a}..{z}] h={z-a+1} x[{xs[0]}..{xs[-1]}] largeur={xs[-1]-xs[0]+1}")
    print(f"  {nom} : {len(lig)} bloc(s) -> " + "  |  ".join(out))
print("  lecture : le dernier bloc de chaque liste est l'intertitre « DEPUIS LE DEBUT, CHEZ TARCUM »")
print("            (587 px en jeu, 582 px dans la maquette : CONTROLE POSITIF de l'appariement).")
print("  -> cout : maquette 1 ligne de 616 px ; jeu 2 lignes empilees de 371 px et 395 px.")
