#!/usr/bin/env python3
# 15 - Le FOND des tuiles : la reference porte un halo interieur (le fond s'eclaircit vers le
# centre de la tuile). On profile le fond sur une ligne SANS glyphe (y_panneau 262, au-dessus du
# chiffre) et on compare bord / centre, en valeur et en ecart bord->centre.
# Repere (01) : REF y0=452, tuile 1 x=50..361 ; JEU-2400 y0=731, tuile 1 x=47..527 (mesures 03).
# Controle positif : la ligne choisie ne doit contenir aucun pixel de glyphe (lum < 60 partout).
# Controle negatif : la meme mesure sur la carte principale (aplat connu) doit rendre un ecart
# bord->centre nul des deux cotes.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, [(50, 361), (384, 695), (718, 1029)]),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, [(47, 527), (552, 1032)]),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0, tuiles in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size}")
    for i, (xa, xb) in enumerate(tuiles, 1):
        y = y0 + 262
        bord = px[xa + 10, y]
        centre = px[(xa + xb) // 2, y]
        mx = max(lum(px[x, y]) for x in range(xa + 4, xb - 4))
        print(f"   tuile {i} y_panneau=262 : bord={bord} (lum {lum(bord)}) "
              f"centre={centre} (lum {lum(centre)}) ecart={lum(centre)-lum(bord)} "
              f"| controle+ lum_max sur la ligne={mx} (doit rester < 60 : pas de glyphe)")
        prof = [lum(px[x, y]) for x in range(xa + 4, xb - 4, max(1, (xb - xa) // 12))]
        print(f"      profil de luminance bord->bord : {prof}")
    # controle negatif : aplat de la carte principale
    y = y0 + 1100
    b = px[560, y]
    c = px[800, y]
    print(f"   CONTROLE- aplat de la carte y_panneau=1100 : x560={b} x800={c} "
          f"ecart={lum(c)-lum(b)}")
    print()
