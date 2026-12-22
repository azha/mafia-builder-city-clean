#!/usr/bin/env python3
# 01 - reperes : cadre dore (.cerne), bornes des boites, echelle.
# Controle positif : largeur du cadre dore en px, identique ref <-> capture (x = identite, 1 px = 1 px).
# Controle negatif : la hauteur du cadre, qui DOIT differer (462 CSS fige en ref, elastique en jeu).
from PIL import Image
import os, sys

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
F = {
 "REF":  os.path.join(D, "reference-1080x2102.png"),
 "J03_2400": os.path.join(D, "captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png"),
 "J03_1920": os.path.join(D, "captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
 "J03_1920B":os.path.join(D, "captures/J03_HorizonPiedBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
 "J05_2400": os.path.join(D, "captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png"),
 "J05_1920": os.path.join(D, "captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
 "J05_1920B":os.path.join(D, "captures/J05_HorizonVideBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
 "HUD":  os.path.join(D, "hud-canon-1176.png"),
}

def dist(p, q):
    return max(abs(p[0]-q[0]), abs(p[1]-q[1]), abs(p[2]-q[2]))

GOLD = (176, 141, 62)   # #b08d3e : .cerne border + .enseigne border-bottom + .cta6 border

def gold_mask_rows(px, w, h, tol=70):
    """pour chaque y, nombre de px proches du dore"""
    out = []
    for y in range(h):
        n = 0
        for x in range(0, w, 2):
            p = px[x, y]
            # dore : R>G>B marque, luminance moyenne
            if p[0] > 95 and p[0] - p[2] > 45 and abs(p[0]-GOLD[0]) < tol+40 and p[1] > p[2]:
                n += 1
        out.append(n*2)
    return out

def gold_mask_cols(px, w, h, y0, y1, tol=70):
    out = []
    for x in range(w):
        n = 0
        for y in range(y0, y1, 2):
            p = px[x, y]
            if p[0] > 95 and p[0] - p[2] > 45 and p[1] > p[2]:
                n += 1
        out.append(n*2)
    return out

for name, path in F.items():
    im = Image.open(path).convert("RGB")
    w, h = im.size
    px = im.load()
    print(f"=== {name}  {os.path.basename(path)}  taille={w}x{h}")
    rows = gold_mask_rows(px, w, h)
    # lignes dorees horizontales : > 60 % de la largeur
    longs = [(y, n) for y, n in enumerate(rows) if n > 0.55*w]
    # regrouper
    groups = []
    for y, n in longs:
        if groups and y - groups[-1][-1][0] <= 2:
            groups[-1].append((y, n))
        else:
            groups.append([(y, n)])
    print("  lignes dorees horizontales (y, largeur couverte) :")
    for g in groups:
        ys = [a for a, _ in g]
        print(f"    y={ys[0]}..{ys[-1]}  n={max(b for _, b in g)}")
    # bordures verticales dorees, sur la moitie basse
    if groups:
        y0 = groups[0][0][0]
        y1 = min(h-1, y0 + 200)
        cols = gold_mask_cols(px, w, h, y0+30, min(h-1, y0+400))
        span = (min(h-1, y0+400) - (y0+30))
        verts = [(x, n) for x, n in enumerate(cols) if n > 0.7*span]
        gv = []
        for x, n in verts:
            if gv and x - gv[-1][-1][0] <= 2:
                gv[-1].append((x, n))
            else:
                gv.append([(x, n)])
        print("  bordures verticales dorees (x) :", [(g[0][0], g[-1][0]) for g in gv])
    print()
