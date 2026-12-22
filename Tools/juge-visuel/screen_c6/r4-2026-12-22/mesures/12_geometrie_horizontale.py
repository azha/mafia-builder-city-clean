#!/usr/bin/env python3
# 12 — Geometrie horizontale : bords verticaux (#2a3648) de l'enseigne, de .elast, de .ct
# et du .pann, dans la reference et les captures. Tout est rendu en CSS depuis le bord
# GAUCHE du panneau (REF x0=3, captures x0=0) : 1 CSS = 3,6 px.
# Controle positif : marge CSS 13 px de .enseigne/.elast/.pann -> bord gauche a 13,0 CSS.
# Controle negatif : une bande prise DANS le fond du panneau (sans boite) -> aucun bord.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CAS = [
    ("REF", "reference-1080x2102.png", 3, [
        ("enseigne", 500, 630), ("elast", 1300, 1560), ("ct carte2", 1100, 1280),
        ("CONTROLE NEGATIF fond sous le cerne", 2082, 2096)]),
    ("J03_2400", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 0, [
        ("enseigne", 560, 720), ("elast", 1200, 1560), ("ct carte", 1000, 1130),
        ("pann", 1650, 1870), ("CONTROLE NEGATIF fond sous le pied", 2100, 2180)]),
    ("J05_2400", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 0, [
        ("elast", 950, 1150), ("bloc Palier", 1290, 1550), ("pann", 1840, 2090)]),
]
BORD = (42, 54, 72)
TOL = 22
ECH = 3.6


def runs(ind, trou=2):
    g = []
    for i in ind:
        if g and i - g[-1][-1] <= trou:
            g[-1].append(i)
        else:
            g.append([i])
    return [(x[0], x[-1]) for x in g]


for nom, rel, px0, bandes in CAS:
    im = Image.open(os.path.join(RAC, rel)).convert("RGB")
    px = im.load()
    print(f"=== {nom} :: {os.path.basename(rel)} :: taille={im.size} :: panneau x0={px0}")
    for lib, y0, y1 in bandes:
        cols = []
        for x in range(0, im.size[0]):
            n = sum(1 for y in range(y0, y1, 2)
                    if all(abs(px[x, y][k] - BORD[k]) <= TOL for k in range(3)))
            if n > 0.75 * ((y1 - y0) // 2):
                cols.append(x)
        r = runs(cols)
        txt = " ".join(f"x={a}..{b} (CSS {(a-px0)/ECH:.1f})" for a, b in r)
        print(f"  {lib:40s} bande y={y0}..{y1} : {txt if r else 'AUCUN BORD'}")
    # marge droite de l'etiquette d'etat (VU) dans la carte
    if nom == "REF":
        print("  temoin VU (REF) encre x 900..958 ; CSS", (958 - px0) / ECH)
    if nom == "J03_2400":
        print("  temoin VU (capture) encre x 930..975 ; CSS", (975 - px0) / ECH)
