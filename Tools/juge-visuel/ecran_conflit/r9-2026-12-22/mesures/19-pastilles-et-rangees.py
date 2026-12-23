#!/usr/bin/env python3
# 19 - Derniers releves : (a) pastilles de cible, boite et lignes de texte au bon seuil
#      (le fond de pastille est (34,42,46) : l'encre se detecte a >60, pas a >110) ;
#      (b) rangees « un envoi » : bord, rayon, et la ligne de cout 1 ligne / 2 lignes.
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"

his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
c63 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png").convert("RGB")
print("histo", his.size, " cadre63", c63.size)
PLI = 2142

print("\n=== (a1) BOITE DES PASTILLES (fenetre 1980..2142, gouttiere = (23,18,19)) ===")
gout = his.getpixel((425, 2090))
print(f"  gouttiere entre pastilles (x=425, y=2090) = {gout}")
for xcol, lib in [(80, "pastille 1"), (460, "pastille 3"), (690, "pastille 4")]:
    ys = [y for y in range(1980, PLI)
          if max(abs(his.getpixel((xcol, y))[k] - gout[k]) for k in range(3)) > 5]
    print(f"  {lib} x={xcol} : boite y[{ys[0]}..{ys[-1]}] hauteur={ys[-1]-ys[0]+1} ; "
          f"pli a {PLI} -> {'BOITE TRANCHEE PAR LE PLI' if ys[-1] >= PLI-2 else 'boite entiere'}")

print("\n=== (a2) LIGNES DE TEXTE DANS CHAQUE PASTILLE (encre > 60 sur fond (34,42,46)) ===")
PAST = [(55, 240, "1 « leurs gros bras »"), (265, 415, "2 « leur argent »"),
        (435, 645, "3 « leurs informateurs »"), (665, 880, "4 « leurs installations »"),
        (898, 1025, "5 « leur tete »")]
for x0, x1, lib in PAST:
    lig = []
    for y in range(2040, PLI):
        n = sum(1 for x in range(x0, x1) if his.getpixel((x, y))[0] > 60)
        if n > 1:
            if lig and y - lig[-1][1] <= 4:
                lig[-1][1] = y
            else:
                lig.append([y, y])
    det = []
    for a, z in lig:
        xs = [x for x in range(x0, x1) if any(his.getpixel((x, y))[0] > 60 for y in range(a, z + 1))]
        det.append(f"y[{a}..{z}] h={z-a+1} x[{xs[0]}..{xs[-1]}]")
    coupe = lig and lig[-1][1] >= PLI - 2
    print(f"  pastille {lib}: {len(lig)} ligne(s) -> " + " | ".join(det) +
          ("   <-- DERNIERE LIGNE TRANCHEE PAR LE PLI" if coupe else ""))

print("\n=== (b1) RANGEES « un envoi » : bord et rayon ===")
for nom, im, yt, yb, xg in [("jeu", his, 1227, 1332, 51), ("maq63", c63, 1005, 1131, 51)]:
    yc = (yt + yb) // 2
    # profil horizontal a mi-hauteur : la boite a-t-elle un liseré distinct de son fond ?
    prof = [im.getpixel((x, yc)) for x in range(xg - 6, xg + 14)]
    print(f"  {nom} rangee 1 y[{yt}..{yb}] : profil x[{xg-6}..{xg+13}] a mi-hauteur =")
    print("      " + " ".join(f"{p[0]:3d}" for p in prof) + "   (canal R)")
    # rayon : largeur de la boite rangee par rangee, depuis le haut
    larg = []
    fondp = im.getpixel((20, yc))
    for y in range(yt, yt + 14):
        xs = [x for x in range(30, 300)
              if max(abs(im.getpixel((x, y))[k] - fondp[k]) for k in range(3)) > 5]
        larg.append(xs[0] if xs else None)
    print(f"      bord gauche de la boite, 14 1res rangees : {larg}")

print("\n=== (b2) LIGNE DE COUT (« ca nous a coute … / la ville a chauffe … ») ===")
for nom, im, y0, y1, bg in [("jeu", his, 1150, 1230, (32, 24, 17)), ("maq63", c63, 880, 960, (33, 24, 17))]:
    lig = []
    for y in range(y0, y1):
        n = sum(1 for x in range(45, 1035) if im.getpixel((x, y))[0] > 100)
        if n > 1:
            if lig and y - lig[-1][1] <= 5:
                lig[-1][1] = y
            else:
                lig.append([y, y])
    det = []
    for a, z in lig:
        xs = [x for x in range(45, 1035) if any(im.getpixel((x, y))[0] > 100 for y in range(a, z + 1))]
        det.append(f"y[{a}..{z}] x[{xs[0]}..{xs[-1]}] largeur={xs[-1]-xs[0]+1}")
    print(f"  {nom}: {len(lig)} ligne(s) -> " + " | ".join(det))
