#!/usr/bin/env python3
# 08 — Profils : (1) montants et pied du cerne, (2) fond du panneau le long d'une verticale
# (halo or du haut), (3) halo interne cyan de .fen, (4) decoupe horizontale des 3 .fen.
# Repere : panneau x0/y0 du script 03 ; 1 CSS = 3,6 px.
# Controle positif (1) : la REFERENCE a 4 cotes (CSS .cerne inset:5px border:1px #b08d3e).
# Controle positif (3) : CSS .fen box-shadow inset 0 0 10px #7fd4d91f -> bord plus cyan que
#   le centre dans la REFERENCE.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IM = [
    ("REF", "reference-1080x2102.png", 3, 434, 22, 1057, 452, 2078),
    ("J03_2400", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 0, 504, 19, 1060, 522, None),
    ("J03_1920", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 0, 403, 19, 1060, 422, None),
    ("J05_2400", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 0, 504, 19, 1060, 522, None),
]
OR = (176, 141, 62)
TOL = 34
ECH = 3.6


def estor(p):
    return abs(p[0] - OR[0]) <= TOL and abs(p[1] - OR[1]) <= TOL and abs(p[2] - OR[2]) <= TOL


def med(v):
    v = sorted(v)
    return v[len(v) // 2]


def runs(ys, trou=4):
    g = []
    for i in ys:
        if g and i - g[-1][-1] <= trou:
            g[-1].append(i)
        else:
            g.append([i])
    return [(x[0], x[-1]) for x in g]


for nom, rel, px0, py0, cg, cd, ch_, cb in IM:
    im = Image.open(os.path.join(RAC, rel)).convert("RGB")
    px = im.load()
    w, h = im.size
    print(f"=== {nom} :: {os.path.basename(rel)} :: taille={im.size}")

    # (1) montants du cerne : runs d'or sur la colonne gauche et droite
    for x, lib in ((cg, "montant gauche"), (cd, "montant droit")):
        ys = [y for y in range(py0, h) if any(estor(px[xx, y]) for xx in (x - 1, x, x + 1))]
        r = runs(ys)
        print(f"  (1) {lib} x={x} : {len(r)} segment(s) ; "
              + " ".join(f"y={a}..{b} ({(b-a+1)}px)" for a, b in r[:4])
              + f"   bas du dernier = {(r[-1][1]-py0)/ECH:.1f} CSS sous le haut du panneau" if r else "   (rien)")
    # pied du cerne : lignes d'or couvrant > 60% de la largeur, cherchees sous le milieu
    bas = [y for y in range(py0 + int(200 * ECH), h)
           if sum(1 for x in range(cg, cd, 4) if estor(px[x, y])) > 0.6 * ((cd - cg) // 4)]
    print(f"  (1) pied du cerne (ligne d'or pleine largeur sous 200 CSS) : {runs(bas) if bas else 'ABSENT'}")

    # (2) fond du panneau le long de la marge gauche (entre cerne et enseigne)
    xa, xb = px0 + 8, px0 + 42
    prof = []
    for y in range(py0 + 10, h - 4, 36):
        c = (med([px[x, y][0] for x in range(xa, xb)]),
             med([px[x, y][1] for x in range(xa, xb)]),
             med([px[x, y][2] for x in range(xa, xb)]))
        prof.append(((y - py0) / ECH, c))
    print("  (2) fond marge gauche (CSS depuis le haut du panneau -> RGB) :")
    print("      " + "  ".join(f"{d:.0f}:#{c[0]:02x}{c[1]:02x}{c[2]:02x}" for d, c in prof[:14]))
    print("      " + "  ".join(f"{d:.0f}:#{c[0]:02x}{c[1]:02x}{c[2]:02x}" for d, c in prof[14:28]))

    # (3) halo interne cyan de .fen : profil horizontal a mi-hauteur de la 1re fenetre
    if nom == "REF":
        fy0, fy1, fx0, fx1 = 679, 792, 50, 364
    else:
        fy0, fy1, fx0, fx1 = 767, 917, 46, 360
        if nom == "J03_1920":
            fy0, fy1 = 666, 816
    ymid = (fy0 + fy1) // 2
    ech = [(x, px[x, ymid]) for x in range(fx0 + 3, fx1 - 3, 10)]
    print(f"  (3) .fen 1 profil horizontal y={ymid} (G-R = part cyan) :")
    print("      " + "  ".join(f"{x}:#{c[0]:02x}{c[1]:02x}{c[2]:02x}" for x, c in ech[:16]))
    bordure = [c for x, c in ech[:3]] + [c for x, c in ech[-3:]]
    centre = [c for x, c in ech[len(ech) // 2 - 2:len(ech) // 2 + 2]]
    gb = lambda L: (med([c[0] for c in L]), med([c[1] for c in L]), med([c[2] for c in L]))
    print(f"      bord={gb(bordure)}  centre={gb(centre)}  (G-R bord={gb(bordure)[1]-gb(bordure)[0]}, "
          f"centre={gb(centre)[1]-gb(centre)[0]})")

    # (4) decoupe horizontale des 3 .fen : colonnes de bordure #2a3648 dans la bande
    BORD = (42, 54, 72)
    cols = []
    for x in range(px0, px0 + 1080 if px0 == 0 else 1077):
        n = sum(1 for y in range(fy0 + 6, fy1 - 6, 3)
                if all(abs(px[x, y][k] - BORD[k]) <= 22 for k in range(3)))
        if n > 0.7 * ((fy1 - fy0 - 12) // 3):
            cols.append(x)
    print(f"  (4) bords verticaux des .fen : {runs(cols, 2)}")
