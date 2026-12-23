#!/usr/bin/env python3
# 05 - Les trous : y a-t-il du texte la ou la reference en a ? On mesure la masse d'encre ET la
# luminance MAXIMALE de la zone (un texte tres sombre serait vu par le max, pas par le seuil).
# Repere (01) : panneau REF y0=452 ; JEU-2400 y0=731 ; JEU-1920 y0=251 ; hauteur 1627 partout.
# Controle positif : la zone "titre de la boite d'explication" (y_panneau 1250..1310) doit etre
# pleine des DEUX cotes (le titre existe dans les deux). Controle negatif : la gouttiere entre la
# carte et la boite (y_panneau 1150..1170) doit etre vide des deux cotes.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731),
    ("JEU-1920", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251),
]
ZONES = [
    ("kicker de la boite d'explication", 1222, 1248, 80, 1000),
    ("CONTROLE+ titre de la boite", 1250, 1312, 80, 1000),
    ("corps de la boite d'explication", 1330, 1435, 80, 1000),
    ("CONTROLE- gouttiere carte/boite", 1150, 1172, 80, 1000),
    ("creux de la carte sous les 4 rangees", 960, 1140, 540, 1010),
    ("colonne portrait sous 'il vous ecoute'", 980, 1120, 90, 500),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0 in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} panneau y0={y0}")
    for titre, a, b, xa, xb in ZONES:
        mx = 0
        enc = 0
        tot = 0
        for y in range(y0 + a, y0 + b):
            for x in range(xa, xb, 2):
                v = lum(px[x, y])
                mx = max(mx, v)
                tot += 1
                if v > 55:
                    enc += 1
        print(f"   {titre:42s} y_panneau[{a},{b}] encre={enc:6d}/{tot:6d} "
              f"({100.0*enc/tot:5.2f}%) lum_max={mx}")
    print()
