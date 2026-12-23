#!/usr/bin/env python3
# 06 - Coupe verticale dans le panneau : toutes les frontieres de boites traversees par une
# colonne choisie HORS texte (x=1015 : dans la plaque de titre, la 3e tuile (ref), la carte ;
# a droite des rangees). On liste les sauts de luminance > 7 avec les couleurs de part et d'autre.
# Repere (01) : panneau REF y0=452 ; JEU-2400 y0=731 ; JEU-1920 y0=251 ; hauteur 1627.
# Controle positif : le filet or sous la plaque (y_panneau 211-217 des deux cotes, mesure 02)
# doit apparaitre dans la coupe. Controle negatif : aucune frontiere dans la gouttiere 1150-1172.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731),
]
X = 1015


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0 in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} colonne x={X} panneau y0={y0}")
    prev = px[X, y0]
    for y in range(y0 + 1, y0 + 1627):
        cur = px[X, y]
        if abs(lum(cur) - lum(prev)) > 7:
            print(f"   y_panneau={y-y0:4d}  {prev} -> {cur}")
        prev = cur
    print()
