#!/usr/bin/env python3
# 04 — Encre : profils de lignes d'encre (luminance au-dessus du fond local) dans des zones
# nommees, + bbox de la 1re lettre capitale pour la hauteur de capitale.
# Repere : panneau x0/y0 du script 03 ; 1 CSS = 3,6 px.
# Controle positif : hauteur de capitale du "L" de L'horizon dans la REFERENCE, attendue
#   17 CSS * ~0,73 (DejaVu Serif) = 12,4 CSS = 44,7 px.
# Controle negatif : une zone de fond pur (marge gauche du panneau) doit rendre 0 ligne d'encre.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
F = {
    "REF": "reference-1080x2102.png",
    "J03_2400": "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
    "J03_1920": "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png",
    "J05_2400": "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
    "J05_1920": "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png",
    "J05B_1920": "captures/J05_HorizonVideBas_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png",
}
PAN = {"REF": (3, 434), "J03_2400": (0, 504), "J03_1920": (0, 403),
       "J05_2400": (0, 504), "J05_1920": (0, 403), "J05B_1920": (0, 403)}
ECH = 3.6

ZONES = [
    # (image, nom, x0,y0,x1,y1, seuil de luminance)
    ("REF", "titre+sous-titre (enseigne)", 60, 484, 1020, 640, 70),
    ("REF", "compteur1 (fen a portee)", 52, 682, 366, 790, 60),
    ("REF", "carte2 TEMOIN (La sequence nommee, vu)", 86, 1081, 1000, 1285, 55),
    ("REF", "pied : CTA + note", 50, 1900, 1030, 2070, 55),
    ("REF", "CONTROLE NEGATIF marge gauche", 28, 700, 44, 1800, 55),
    ("J03_2400", "titre+sous-titre (enseigne)", 60, 554, 1020, 727, 70),
    ("J03_2400", "compteur1 (fen a portee)", 50, 770, 358, 914, 60),
    ("J03_2400", "carte1 (Des consignes plus longues, vu)", 80, 982, 1005, 1137, 55),
    ("J03_2400", "elast VIDE sous la carte", 80, 1200, 1005, 1560, 24),
    ("J03_2400", "pann (Ce qui s'ouvre, et pourquoi)", 50, 1639, 1030, 1884, 55),
    ("J03_2400", "pied : CTA + Plus tard", 46, 1918, 1034, 2180, 55),
    ("J03_2400", "CONTROLE NEGATIF marge gauche", 26, 800, 42, 1800, 55),
    ("J05_2400", "elast (rien + paliers)", 50, 918, 1030, 1786, 40),
    ("J05_2400", "pann (pourquoi c'est vide)", 50, 1825, 1030, 2101, 55),
    ("J05_1920", "elast (rien + paliers)", 50, 817, 1030, 1306, 40),
    ("J05B_1920", "elast (rien + paliers) DEFILE", 50, 817, 1030, 1306, 40),
]


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def runs(vals, seuil=1):
    out, cur = [], None
    for i, v in enumerate(vals):
        if v >= seuil:
            cur = [i, i] if cur is None else [cur[0], i]
        else:
            if cur:
                out.append(tuple(cur))
            cur = None
    if cur:
        out.append(tuple(cur))
    return out


cache = {}
for img, nom, x0, y0, x1, y1, S in ZONES:
    if img not in cache:
        im = Image.open(os.path.join(RAC, F[img])).convert("RGB")
        cache[img] = (im, im.load())
        print(f"### ouvert {img} :: {os.path.basename(F[img])} :: taille={im.size}")
    im, px = cache[img]
    pX0, pY0 = PAN[img]
    # fond local : mediane des luminances de la zone
    ech = sorted(lum(px[x, y]) for y in range(y0, y1, 3) for x in range(x0, x1, 3))
    fond = ech[len(ech) // 2]
    prof = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > fond + S)
        prof.append(n)
    rr = runs(prof, 2)
    print(f"--- {img} / {nom} : zone=({x0},{y0},{x1},{y1}) fond_lum={fond:.1f} seuil=+{S}")
    for a, b in rr:
        ya, yb = y0 + a, y0 + b
        # etendue horizontale de la ligne
        xs = [x for y in range(ya, yb + 1) for x in range(x0, x1) if lum(px[x, y]) > fond + S]
        print(f"    ligne y={ya}..{yb} h={yb-ya+1}px ({(yb-ya+1)/ECH:.2f} CSS)  "
              f"haut={(ya-pY0)/ECH:.1f} CSS  x={min(xs)}..{max(xs)} "
              f"(CSS {(min(xs)-pX0)/ECH:.1f}..{(max(xs)-pX0)/ECH:.1f})")
    if not rr:
        print("    (aucune ligne d'encre)")
