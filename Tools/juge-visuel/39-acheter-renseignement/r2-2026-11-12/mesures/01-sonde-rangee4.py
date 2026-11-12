#!/usr/bin/env python3
"""Sonde : signature de la 4e rangee (boite pointillee + PARTI rouge) et du cadre de la liste."""
import os
from PIL import Image
D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def op(p):
    im = Image.open(p).convert("RGB"); print(f"  OUVERT {os.path.relpath(p,D)} -> {im.size}"); return im

c = op(f"{D}/captures/E14c_Renseignement_1080x1920.png")
W, H = c.size
px = c.load()

print("\n-- profil de luminance par ligne, x in [70,1010], y 840..1400 --")
for y in range(840, 1400):
    row = [px[x, y] for x in range(70, 1010, 2)]
    lum = [sum(p)/3 for p in row]
    moy = sum(lum)/len(lum)
    nbr = sum(1 for l in lum if l > 40)   # pixels "clairs"
    if nbr > 100 or moy > 25:
        print(f"  y={y:4d} moy={moy:6.2f} clairs={nbr:4d}/{len(lum)}")
