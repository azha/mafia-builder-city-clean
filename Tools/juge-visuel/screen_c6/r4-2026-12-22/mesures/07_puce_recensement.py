#!/usr/bin/env python3
# 07 — Recensement de couleurs dans la fenetre de la puce.
# Motif : l'or #d9ab4e et le beige #b9ad92 ont la MEME luminance (174 vs 173) : un "pixel le
# plus lumineux" ne les separe pas. On recense donc par teinte (R-B) toutes les couleurs
# d'encre de la fenetre.
# Controle positif : la REF doit rendre des pixels a R-B eleve (or, R-B = 217-78 = 139).
# Controle negatif : fenetre de fond pur de la meme carte -> aucune encre.
import os
from collections import Counter
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
F = {
    "REF": "reference-1080x2102.png",
    "J03_2400": "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
    "J03_1920": "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png",
}
ZONES = [
    ("REF", "puce cond. carte2 ligne1", 118, 1196, 144, 1222, 30),
    ("REF", "texte cond. carte2 ligne1 (temoin texte)", 146, 1196, 300, 1222, 30),
    ("REF", "CONTROLE NEGATIF fond carte2 (vierge)", 700, 1230, 900, 1270, 30),
    ("J03_2400", "puce cond. carte unique", 104, 1086, 130, 1120, 30),
    ("J03_2400", "texte cond. carte unique (temoin texte)", 132, 1086, 300, 1120, 30),
    ("J03_2400", "CONTROLE NEGATIF fond carte (vierge)", 700, 1116, 900, 1132, 30),
    ("J03_1920", "puce cond. carte unique", 104, 985, 130, 1019, 30),
]


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


cache = {}
for img in F:
    im = Image.open(os.path.join(RAC, F[img])).convert("RGB")
    cache[img] = im.load()
    print(f"### ouvert {img} :: {os.path.basename(F[img])} :: taille={im.size}")

print()
for img, nom, x0, y0, x1, y1, S in ZONES:
    px = cache[img]
    fonds = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1))
    fond = fonds[len(fonds) // 4]
    c = Counter()
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            if lum(p) > fond + S:
                c[p] += 1
    tot = sum(c.values())
    print(f"--- {img} / {nom} : {tot} px d'encre (fond_lum={fond:.0f}, seuil +{S})")
    for p, n in c.most_common(4):
        print(f"      #{p[0]:02x}{p[1]:02x}{p[2]:02x}  n={n}  R-B={p[0]-p[2]:+d}  lum={lum(p):.0f}")
    if tot == 0:
        print("      (aucune encre)")
