#!/usr/bin/env python3
# 03 - Reperage automatique des grandes structures (cartes, parchemin, bandeau bas)
#      dans la reference (cadre 59) et dans la capture 1080x2400.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
cho = Image.open(R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png").convert("RGB")
print("ref", ref.size, " cap", cap.size, " cho", cho.size)


def lum(p):
    return 0.299 * p[0] + 0.587 * p[1] + 0.114 * p[2]


def profil_colonne(im, x, y0, y1, pas=1):
    """frontieres verticales : rangees ou la couleur en x saute de plus de seuil"""
    out = []
    prev = im.getpixel((x, y0))
    for y in range(y0 + pas, y1, pas):
        p = im.getpixel((x, y))
        d = max(abs(p[i] - prev[i]) for i in range(3))
        if d > 8:
            out.append((y, prev, p, d))
        prev = p
    return out


print("\n=== REFERENCE : frontieres verticales le long de x=540 (centre), corps y 434..2102 ===")
for y, a, b, d in profil_colonne(ref, 540, 434, 2102):
    print(f"  y={y:4d}  {a} -> {b}  (d={d})")

print("\n=== CAPTURE 2400 : frontieres verticales le long de x=540, corps y 504..2400 ===")
for y, a, b, d in profil_colonne(cap, 540, 504, 2400):
    print(f"  y={y:4d}  {a} -> {b}  (d={d})")

print("\n=== CAPTURE choisi : frontieres verticales le long de x=540, corps y 504..2400 ===")
for y, a, b, d in profil_colonne(cho, 540, 504, 2400):
    print(f"  y={y:4d}  {a} -> {b}  (d={d})")
