#!/usr/bin/env python3
# 05 — Couleurs : mediane d'une fenetre d'aplat (a >=3 px de tout bord) et couleur de coeur
# de glyphe (mediane du decile le plus lumineux de la bbox d'encre) + contraste WCAG.
# Controle positif : l'or du titre doit rendre ~#f2c96b (token CSS .enseigne b) dans la REFERENCE.
# Controle negatif : le fond de .fen (#0a0e16) et le fond de .ct (#111823) sont des tokens
#   DIFFERENTS -> l'instrument doit les separer (sinon il ne discrimine pas).
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
F = {
    "REF": "reference-1080x2102.png",
    "J03_2400": "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
    "J05_2400": "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
}

APLATS = [
    ("REF", "fond panneau (marge gauche)", 30, 900, 44, 1000),
    ("REF", "fond .enseigne (au-dessus du titre)", 80, 495, 300, 508),
    ("REF", "fond .fen (compteur 1)", 70, 688, 130, 698),
    ("REF", "fond .elast (gouttiere entre carte1 et carte2)", 200, 1066, 900, 1074),
    ("REF", "fond .ct carte2 (zone vierge a droite)", 600, 1225, 900, 1265),
    ("REF", "fond .cta6 (PRENDRE)", 120, 1930, 300, 1965),
    ("J03_2400", "fond panneau (marge gauche)", 28, 1000, 42, 1100),
    ("J03_2400", "fond .enseigne (au-dessus du titre)", 80, 565, 300, 580),
    ("J03_2400", "fond .fen (compteur 1)", 70, 776, 130, 790),
    ("J03_2400", "fond .elast (vide sous la carte)", 200, 1250, 900, 1400),
    ("J03_2400", "fond .ct carte (zone vierge a droite/bas)", 700, 1118, 960, 1130),
    ("J03_2400", "fond .cta6 (La prendre)", 120, 1950, 300, 1985),
    ("J03_2400", "fond .pann (Ce qui s'ouvre)", 700, 1805, 1000, 1870),
    ("J05_2400", "fond .elast (au-dessus du texte vide)", 150, 960, 900, 1120),
    ("J05_2400", "fond bloc Palier (zone vierge a droite)", 700, 1490, 960, 1540),
    ("J05_2400", "fond .pann (pourquoi c'est vide)", 700, 2070, 1000, 2095),
]

TEXTES = [
    # image, nom, bbox d'encre, bbox du fond de reference pour le contraste
    ("REF", "titre L'horizon", 332, 513, 736, 560, (80, 495, 300, 508)),
    ("REF", "sous-titre CE QUI S'OUVRE...", 209, 589, 863, 608, (80, 495, 300, 508)),
    ("REF", "chiffre 02 (compteur)", 153, 701, 215, 741, (70, 688, 130, 698)),
    ("REF", "/5 du compteur", 216, 705, 258, 741, (70, 688, 130, 698)),
    ("REF", "etiquette A PORTEE", 140, 757, 266, 774, (70, 688, 130, 698)),
    ("REF", "titre carte2 La sequence nommee", 118, 1104, 530, 1140, (600, 1225, 900, 1265)),
    ("REF", "cle capability.named_sequence", 118, 1145, 430, 1173, (600, 1225, 900, 1265)),
    ("REF", "condition 1 (texte)", 145, 1201, 512, 1218, (600, 1225, 900, 1265)),
    ("REF", "puce . condition 1", 126, 1201, 140, 1218, (600, 1225, 900, 1265)),
    ("REF", "etiquette VU carte2", 900, 1104, 958, 1122, (600, 1225, 900, 1265)),
    ("REF", "CTA PRENDRE - 3 JETONS", 330, 1930, 750, 1965, (120, 1930, 300, 1965)),
    ("REF", "note6 ecarter une carte", 365, 2018, 716, 2036, (30, 2010, 44, 2060)),
    ("J03_2400", "titre L'horizon", 331, 602, 749, 648, (80, 565, 300, 580)),
    ("J03_2400", "sous-titre ce qui manque encore", 323, 667, 756, 688, (80, 565, 300, 580)),
    ("J03_2400", "chiffre 01 (compteur)", 154, 812, 215, 852, (70, 776, 130, 790)),
    ("J03_2400", "/1 du compteur", 216, 820, 253, 852, (70, 776, 130, 790)),
    ("J03_2400", "etiquette A PORTEE", 139, 862, 266, 879, (70, 776, 130, 790)),
    ("J03_2400", "titre carte Des consignes plus longues", 109, 1005, 640, 1039, (700, 1118, 960, 1130)),
    ("J03_2400", "description de carte", 108, 1054, 865, 1076, (700, 1118, 960, 1130)),
    ("J03_2400", "condition (texte)", 128, 1091, 538, 1113, (700, 1118, 960, 1130)),
    ("J03_2400", "puce . condition", 108, 1091, 124, 1113, (700, 1118, 960, 1130)),
    ("J03_2400", "etiquette VU carte", 930, 1005, 975, 1025, (700, 1118, 960, 1130)),
    ("J03_2400", "pann titre Ce qui s'ouvre et pourquoi", 85, 1673, 794, 1717, (700, 1805, 1000, 1870)),
    ("J03_2400", "pann corps", 86, 1733, 968, 1762, (700, 1805, 1000, 1870)),
    ("J03_2400", "CTA La prendre", 430, 1940, 650, 1990, (120, 1950, 300, 1985)),
    ("J03_2400", "Plus tard", 456, 2051, 623, 2072, (28, 2040, 42, 2090)),
    ("J05_2400", "rien ligne1", 317, 1168, 755, 1195, (150, 960, 900, 1120)),
    ("J05_2400", "Palier 2", 150, 1308, 274, 1334, (700, 1490, 960, 1540)),
    ("J05_2400", "sous-ligne on ne sait pas encore", 159, 1358, 942, 1387, (700, 1490, 960, 1540)),
    ("J05_2400", "puce . Palier 2", 118, 1308, 132, 1334, (700, 1490, 960, 1540)),
    ("J05_2400", "pann kicker pourquoi c'est vide", 84, 1854, 370, 1873, (700, 2070, 1000, 2095)),
    ("J05_2400", "pann titre Les cartes viennent du monde", 85, 1893, 990, 1938, (700, 2070, 1000, 2095)),
    ("J05_2400", "pann corps", 85, 2009, 963, 2038, (700, 2070, 1000, 2095)),
]


def med(vals):
    v = sorted(vals)
    return v[len(v) // 2]


def mediane_fenetre(px, x0, y0, x1, y1):
    rs, gs, bs = [], [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            rs.append(p[0]); gs.append(p[1]); bs.append(p[2])
    return (med(rs), med(gs), med(bs)), len(rs)


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def coeur(px, x0, y0, x1, y1):
    ps = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    ps.sort(key=lum, reverse=True)
    k = max(1, len(ps) // 10)
    hauts = ps[:k]
    return (med([p[0] for p in hauts]), med([p[1] for p in hauts]), med([p[2] for p in hauts])), len(ps)


def lin(c):
    c = c / 255.0
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


def L(p):
    return 0.2126 * lin(p[0]) + 0.7152 * lin(p[1]) + 0.0722 * lin(p[2])


def contraste(a, b):
    la, lb = L(a), L(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


cache = {}
for img in F:
    im = Image.open(os.path.join(RAC, F[img])).convert("RGB")
    cache[img] = (im, im.load())
    print(f"### ouvert {img} :: {os.path.basename(F[img])} :: taille={im.size}")

print("\n--- APLATS (mediane de fenetre) ---")
for img, nom, x0, y0, x1, y1 in APLATS:
    c, n = mediane_fenetre(cache[img][1], x0, y0, x1, y1)
    print(f"{img:10s} {nom:48s} #{c[0]:02x}{c[1]:02x}{c[2]:02x} rgb{c}  n={n}")

print("\n--- TEXTES (coeur de glyphe = decile haut) + contraste sur fond mesure ---")
for img, nom, x0, y0, x1, y1, fb in TEXTES:
    px = cache[img][1]
    c, n = coeur(px, x0, y0, x1, y1)
    f, _ = mediane_fenetre(px, *fb)
    print(f"{img:10s} {nom:42s} encre #{c[0]:02x}{c[1]:02x}{c[2]:02x} "
          f"fond #{f[0]:02x}{f[1]:02x}{f[2]:02x}  contraste={contraste(c, f):.2f}:1   n={n}")
