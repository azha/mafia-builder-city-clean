#!/usr/bin/env python3
# 04 - Anatomie de la carte 1 (La Coil, selectionnee) : bords, ecusson, textes, pastille.
#      Repere : corps ref y=434, corps capture y=504 (script 01). Offset Y = +70. Echelle X = 1,000.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)
OFF = 70  # 504 - 434


def ink_cols(im, x0, x1, y0, y1, bg, T):
    """colonnes contenant de l'encre (ecart max canal > T par rapport a bg)"""
    cols = []
    for x in range(x0, x1):
        for y in range(y0, y1):
            p = im.getpixel((x, y))
            if max(abs(p[i] - bg[i]) for i in range(3)) > T:
                cols.append(x)
                break
    return cols


def ink_rows(im, x0, x1, y0, y1, bg, T):
    rows = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = im.getpixel((x, y))
            if max(abs(p[i] - bg[i]) for i in range(3)) > T:
                rows.append(y)
                break
    return rows


def seg(cols):
    """segments contigus (tolerance 3 px de trou)"""
    out = []
    for c in cols:
        if out and c - out[-1][1] <= 4:
            out[-1][1] = c
        else:
            out.append([c, c])
    return [tuple(s) for s in out]


def bbox(im, x0, x1, y0, y1, bg, T):
    cs = ink_cols(im, x0, x1, y0, y1, bg, T)
    rs = ink_rows(im, x0, x1, y0, y1, bg, T)
    if not cs or not rs:
        return None
    return (cs[0], rs[0], cs[-1], rs[-1])


# ---------------------------------------------------------------- bords de carte
print("\n=== BORDS DE LA CARTE 1 : profil horizontal sur la rangee du bord haut ===")
# bord haut dore : ref y 919..925, cap y 993..1001 (script 03)
for nom, im, y in [("ref", ref, 922), ("cap", cap, 997)]:
    xs = [x for x in range(0, 1080) if im.getpixel((x, y))[0] > 90 and im.getpixel((x, y))[0] > im.getpixel((x, y))[2] + 40]
    print(f"{nom}  y={y}  bord dore de x={xs[0]} a x={xs[-1]}  (largeur {xs[-1]-xs[0]+1} px)")

print("\n=== EPAISSEUR DU BORD DORE (colonne x=540, haut de carte) ===")
for nom, im, y0, y1 in [("ref", ref, 910, 935), ("cap", cap, 985, 1010)]:
    ep = [y for y in range(y0, y1) if im.getpixel((540, y))[0] > 90 and im.getpixel((540, y))[0] > im.getpixel((540, y))[2] + 40]
    print(f"{nom}  rangees dorees : {ep}  -> epaisseur {len(ep)} px")

print("\n=== COULEUR DU BORD DORE (mediane de 40 px au centre du trait) ===")
for nom, im, y in [("ref", ref, 922), ("cap", cap, 999)]:
    px = [im.getpixel((x, y)) for x in range(400, 680)]
    med = tuple(sorted(p[c] for p in px)[len(px) // 2] for c in range(3))
    print(f"{nom}  y={y}  mediane={med}")

print("\n=== FOND DE LA CARTE 1 (mediane d'une fenetre vide, loin des bords) ===")
for nom, im, y0, y1 in [("ref", ref, 1040, 1070), ("cap", cap, 1110, 1140)]:
    px = [im.getpixel((x, y)) for x in range(700, 780) for y in range(y0, y1)]
    med = tuple(sorted(p[c] for p in px)[len(px) // 2] for c in range(3))
    print(f"{nom}  fenetre x700-780 y{y0}-{y1}  mediane={med}")

# ---------------------------------------------------------------- ecusson
print("\n=== ECUSSON (medaillon C) : bbox de l'encre ===")
for nom, im, y0, y1, bg in [("ref", ref, 930, 1080, (46, 33, 20)), ("cap", cap, 1005, 1155, (46, 34, 22))]:
    b = bbox(im, 60, 220, y0, y1, bg, 22)
    print(f"{nom}  bbox={b}  largeur={b[2]-b[0]+1} hauteur={b[3]-b[1]+1}")

# ---------------------------------------------------------------- textes de la carte 1
print("\n=== TEXTES DE LA CARTE 1 : segments d'encre par bande de rangees ===")
CAS = [
    ("ref  nom 'La Coil'",        ref, 200, 460, 952, 990, (46, 33, 20), 40),
    ("cap  nom 'La Coil'",        cap, 200, 460, 1028, 1066, (46, 34, 22), 40),
    ("ref  sous-titre",           ref, 200, 460, 996, 1052, (46, 33, 20), 22),
    ("cap  sous-titre",           cap, 200, 460, 1072, 1128, (46, 34, 22), 22),
    ("ref  statut (1 ligne)",     ref, 430, 810, 990, 1025, (46, 33, 20), 22),
    ("cap  statut (2 lignes)",    cap, 430, 810, 1046, 1110, (46, 34, 22), 22),
]
for nom, im, x0, x1, y0, y1, bg, T in CAS:
    cs = ink_cols(im, x0, x1, y0, y1, bg, T)
    rs = ink_rows(im, x0, x1, y0, y1, bg, T)
    print(f"{nom:24s} x[{cs[0]}..{cs[-1]}] larg={cs[-1]-cs[0]+1}  y[{rs[0]}..{rs[-1]}] haut={rs[-1]-rs[0]+1}")

# ---------------------------------------------------------------- pastille
print("\n=== PASTILLE (CE SOIR / EN COURS) : cadre et encre interieure ===")
for nom, im, y0, y1, bg in [("ref CE SOIR", ref, 975, 1035, (46, 33, 20)),
                            ("cap EN COURS", cap, 1045, 1115, (46, 34, 22))]:
    b = bbox(im, 780, 1030, y0, y1, bg, 22)
    print(f"{nom:13s} cadre bbox={b}  largeur={b[2]-b[0]+1} hauteur={b[3]-b[1]+1}")
    # encre du libelle : a l'interieur du cadre, 6 px de marge
    ix0, iy0, ix1, iy1 = b[0] + 6, b[1] + 6, b[2] - 5, b[3] - 5
    fond = im.getpixel((ix0 + 2, (iy0 + iy1) // 2))
    cs = ink_cols(im, ix0, ix1, iy0, iy1, fond, 40)
    rs = ink_rows(im, ix0, ix1, iy0, iy1, fond, 40)
    print(f"{'':13s} libelle encre x[{cs[0]}..{cs[-1]}] y[{rs[0]}..{rs[-1]}]"
          f"  marge gauche={cs[0]-b[0]} px  marge droite={b[2]-cs[-1]} px"
          f"  marge haut={rs[0]-b[1]} bas={b[3]-rs[-1]}")

# ---------------------------------------------------------------- arithmetique du retour a la ligne
print("\n=== ARITHMETIQUE DU RETOUR A LA LIGNE (carte 1) ===")
# largeur d'encre du statut sur UNE ligne, mesuree sur la carte 2 (meme chaine, meme corps)
for nom, im, y0, y1, bg in [("ref carte 2", ref, 1170, 1215, (36, 28, 20)),
                            ("cap carte 2", cap, 1240, 1290, (36, 29, 23))]:
    cs = ink_cols(im, 600, 1010, y0, y1, bg, 22)
    print(f"{nom}  'on n'a jamais croise leur route' sur 1 ligne : x[{cs[0]}..{cs[-1]}] largeur={cs[-1]-cs[0]+1}")
