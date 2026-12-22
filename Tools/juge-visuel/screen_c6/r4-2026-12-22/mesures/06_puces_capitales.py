#!/usr/bin/env python3
# 06 — Puces et hauteurs de capitale.
#  (a) puce "·" des conditions : couleur du pixel le plus lumineux d'une fenetre serree
#      (la puce fait ~12 px d'encre : une mediane de decile la noie).
#  (b) hauteur de capitale : bbox d'encre d'UNE capitale isolee par sa fenetre en x.
# Controle positif (a) : REF puce = #d9ab4e (token CSS .cnd6 span::before).
# Controle positif (b) : "L" de L'horizon REF ~ 17 CSS * 0,73 = 44,7 px.
# Controle negatif (a) : une fenetre prise 40 px a droite de la puce (fond de carte) doit
#   rendre la couleur du fond, pas une couleur d'encre.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
F = {
    "REF": "reference-1080x2102.png",
    "J03_2400": "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
    "J05_2400": "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
}
ECH = 3.6

PUCES = [
    ("REF", "puce condition c2 l1 (attendu #d9ab4e)", 120, 1198, 142, 1222),
    ("REF", "puce condition c2 l2", 120, 1232, 142, 1258),
    ("REF", "CONTROLE NEGATIF fond de carte 40px a droite", 160, 1232, 182, 1258),
    ("REF", "puce croix rouge carte3 (attendu #ff5a4d)", 120, 1420, 146, 1452),
    ("J03_2400", "puce condition (carte unique)", 104, 1088, 128, 1118),
    ("J03_2400", "CONTROLE NEGATIF fond de carte 40px a droite", 150, 1088, 172, 1118),
    ("J05_2400", "puce Palier 2", 112, 1305, 136, 1338),
    ("J05_2400", "puce Palier 5", 112, 1503, 136, 1536),
]

CAPS = [
    # image, nom, fenetre x serree sur UNE capitale, bande y
    ("REF", "L de L'horizon (titre)", 330, 505, 372, 568),
    ("J03_2400", "L de L'horizon (titre)", 329, 594, 371, 656),
    ("REF", "L de La sequence nommee (titre carte)", 116, 1098, 146, 1145),
    ("J03_2400", "D de Des consignes plus longues (titre carte)", 107, 999, 143, 1046),
    ("REF", "P de PRENDRE (CTA)", 330, 1925, 362, 1972),
    ("J03_2400", "L de La prendre (CTA)", 430, 1935, 462, 1998),
    ("J05_2400", "R de Rien ne s'ouvre (etat vide)", 315, 1160, 348, 1202),
    ("J05_2400", "P de Palier 2", 150, 1300, 176, 1340),
    ("J05_2400", "L de Les cartes viennent (pann b)", 83, 1885, 115, 1945),
    ("J03_2400", "C de Ce qui s'ouvre (pann b)", 83, 1665, 120, 1725),
]


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


cache = {}
for img in F:
    im = Image.open(os.path.join(RAC, F[img])).convert("RGB")
    cache[img] = (im, im.load())
    print(f"### ouvert {img} :: {os.path.basename(F[img])} :: taille={im.size}")

print("\n--- (a) PUCES : 3 pixels les plus lumineux de la fenetre ---")
for img, nom, x0, y0, x1, y1 in PUCES:
    px = cache[img][1]
    ps = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum, reverse=True)
    top = ps[:3]
    print(f"{img:10s} {nom:46s} " + " ".join(f"#{p[0]:02x}{p[1]:02x}{p[2]:02x}" for p in top)
          + f"   (fenetre {x1-x0}x{y1-y0})")

print("\n--- (b) HAUTEURS DE CAPITALE (bbox d'encre d'une capitale) ---")
for img, nom, x0, y0, x1, y1 in CAPS:
    px = cache[img][1]
    fonds = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1))
    fond = fonds[len(fonds) // 4]
    ys = [y for y in range(y0, y1)
          if any(lum(px[x, y]) > fond + 45 for x in range(x0, x1))]
    if ys:
        h = ys[-1] - ys[0] + 1
        print(f"{img:10s} {nom:46s} y={ys[0]}..{ys[-1]}  h={h} px = {h/ECH:.2f} CSS")
    else:
        print(f"{img:10s} {nom:46s} (rien)")
