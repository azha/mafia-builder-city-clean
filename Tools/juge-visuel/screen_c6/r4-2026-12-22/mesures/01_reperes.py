#!/usr/bin/env python3
# 01 — Reperes : trouver le "cerne" (cadre or #b08d3e) dans la reference et les captures.
# Controle positif : la couleur cible est le token CSS .hrz6 .cerne border 1px solid #b08d3e.
# Controle negatif : on cherche aussi un or FAUX (#3eb0b0) qui ne doit rien trouver.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IMGS = [
    ("REF", os.path.join(RAC, "reference-1080x2102.png")),
    ("J03_2400", os.path.join(RAC, "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")),
    ("J03_1920", os.path.join(RAC, "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")),
    ("J05_2400", os.path.join(RAC, "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")),
    ("J05_1920", os.path.join(RAC, "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")),
    ("J05B_1920", os.path.join(RAC, "captures/J05_HorizonVideBas_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")),
]
OR = (176, 141, 62)      # #b08d3e
FAUX = (62, 176, 176)    # controle negatif


def proche(p, c, tol):
    return abs(p[0] - c[0]) <= tol and abs(p[1] - c[1]) <= tol and abs(p[2] - c[2]) <= tol


def bbox(im, cible, tol=46):
    px = im.load()
    w, h = im.size
    xs, ys = [], []
    cols = {}
    rows = {}
    for y in range(0, h, 2):
        for x in range(0, w, 2):
            p = px[x, y]
            if proche(p, cible, tol):
                xs.append(x); ys.append(y)
                cols[x] = cols.get(x, 0) + 1
                rows[y] = rows.get(y, 0) + 1
    if not xs:
        return None
    # colonnes "verticales" : celles ou l'or occupe beaucoup de lignes -> montants du cerne
    top_cols = sorted(cols.items(), key=lambda kv: -kv[1])[:6]
    top_rows = sorted(rows.items(), key=lambda kv: -kv[1])[:6]
    return (min(xs), min(ys), max(xs), max(ys), len(xs), sorted(top_cols), sorted(top_rows))


for nom, chemin in IMGS:
    im = Image.open(chemin).convert("RGB")
    print(f"=== {nom} :: {os.path.basename(chemin)} :: taille={im.size}")
    b = bbox(im, OR)
    print("   or #b08d3e bbox(x0,y0,x1,y1), n, colonnes-fortes, lignes-fortes :")
    print("   ", b)
    bf = bbox(im, FAUX)
    print("   CONTROLE NEGATIF or-faux #3eb0b0 :", bf)
