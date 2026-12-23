#!/usr/bin/env python3
# 02 - Ou p2400 et conflit_coup_choisi different-ils ? (diagnostic du controle positif)
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/recapture-2026-12-23/"
a = Image.open(R + "planche_le_conflit_design_system_1080x2400.png").convert("RGB")
b = Image.open(R + "conflit_coup_choisi_deterministe.png").convert("RGB")
print("p2400 ", a.size, " choisi", b.size)

print("\n=== profil par rangee : nb de px differents (>6/255), 1 px sur 2 en x ===")
for y in range(0, 2400, 20):
    n = 0
    for x in range(0, 1080, 2):
        pa, pb = a.getpixel((x, y)), b.getpixel((x, y))
        if max(abs(pa[i] - pb[i]) for i in range(3)) > 6:
            n += 1
    bar = "#" * (n // 10)
    print(f"y={y:4d}  {n:4d}/540  {bar}")

print("\n=== amplitude max de l'ecart, par bande ===")
for y0, y1, nom in [(504, 700, "titre"), (700, 940, "replique"), (940, 1160, "carte 1"),
                    (1160, 1700, "cartes 2-4"), (1700, 2180, "vide bas")]:
    mx = 0
    nd = 0
    tot = 0
    for y in range(y0, y1, 3):
        for x in range(0, 1080, 3):
            tot += 1
            pa, pb = a.getpixel((x, y)), b.getpixel((x, y))
            d = max(abs(pa[i] - pb[i]) for i in range(3))
            mx = max(mx, d)
            if d > 6:
                nd += 1
    print(f"{nom:12s} y[{y0}:{y1}]  max delta={mx:3d}  px>6 : {nd}/{tot} = {100.0*nd/tot:.2f} %")

print("\n=== echantillons apparies sur un aplat de fond de panneau (x=30) ===")
for y in [560, 760, 1000, 1300, 1800, 2000]:
    print(f"y={y:4d}  p2400={a.getpixel((30, y))}  choisi={b.getpixel((30, y))}")
