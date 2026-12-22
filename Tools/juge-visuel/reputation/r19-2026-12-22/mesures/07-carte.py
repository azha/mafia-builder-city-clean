#!/usr/bin/env python3
# 07 - La carte principale : plaque portrait (colonne gauche) et les 4 rangees (colonne droite).
# Deux coupes verticales HORS texte : x=990 (dans les rangees, a droite des libelles) et
# x=300 (dans la plaque portrait, au-dessus/au-dessous de l'avatar -> donne ses liserés).
# Repere (01) : panneau REF y0=452 ; JEU-2400 y0=731 ; JEU-1920 y0=251.
# Controle positif : le liseré or de la plaque portrait (176,141,62) doit sortir des deux cotes.
# Controle negatif : la coupe x=990 ne doit PAS trouver de liseré or (les rangees n'en ont pas
# dans l'etat nominal "rien absorbe").
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452),
    ("REF-indetermine", f"{R}/reputation/reference-indetermine-1080x2102.png", 452),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731),
    ("JEU-1920", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251),
    ("JEU-1920-t1s", f"{R}/passe-complete-2026-12-22/004-screen-b3-reputation-t1s-1080x1920.png", 251),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0 in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} panneau y0={y0}")
    for X, etiq in ((990, "rangees"), (300, "plaque portrait")):
        sauts = []
        prev = px[X, y0 + 396]
        for y in range(y0 + 397, y0 + 1162):
            cur = px[X, y]
            if abs(lum(cur) - lum(prev)) > 7:
                sauts.append((y - y0, prev, cur))
            prev = cur
        print(f"  coupe x={X} ({etiq}) : {len(sauts)} frontieres")
        for yy, a, b in sauts:
            print(f"      y_panneau={yy:4d}  {a} -> {b}")
    print()
