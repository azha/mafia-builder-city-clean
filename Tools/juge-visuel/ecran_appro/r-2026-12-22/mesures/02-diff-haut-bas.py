#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Les deux captures 1080x2400 (« haut » et « bas ») diffèrent-elles, et où ?
Contrôle positif : la bande du HUD (y 0-500) doit être IDENTIQUE (0 px) — même écran, même état.
Contrôle négatif : si TOUT était identique, le script le dirait (bbox None).
"""
from PIL import Image, ImageChops
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22"
a = Image.open(f"{BASE}/E03_Chanedappro_1080x2400.png").convert("RGB")
b = Image.open(f"{BASE}/E03_Chanedappro_bas_1080x2400.png").convert("RGB")
print("haut :", os.path.basename(f"{BASE}/E03_Chanedappro_1080x2400.png"), a.size)
print("bas  :", os.path.basename(f"{BASE}/E03_Chanedappro_bas_1080x2400.png"), b.size)

d = ImageChops.difference(a, b).convert("L")
print("bbox des différences :", d.getbbox())
px = d.load()
w, h = d.size
# par bande de 100 px : combien de pixels diffèrent de plus de 8/255
print("\nbande y        px>8    part")
for y0 in range(0, h, 100):
    n = sum(1 for y in range(y0, min(y0 + 100, h)) for x in range(w) if px[x, y] > 8)
    print(f"  {y0:5d}-{min(y0+100,h):5d}  {n:7d}  {100*n/(100*w):6.2f} %")

# contrôle positif explicite
n_hud = sum(1 for y in range(0, 500) for x in range(w) if px[x, y] > 8)
print(f"\nCONTRÔLE POSITIF (HUD y 0-500, doit être 0) : {n_hud} px")
n_bon = sum(1 for y in range(737, 1227) for x in range(w) if px[x, y] > 8)
print(f"CONTRÔLE POSITIF (le bon y 737-1227, même état) : {n_bon} px")
n_bande = sum(1 for y in range(1920, 2400) for x in range(w) if px[x, y] > 8)
print(f"CONTRÔLE POSITIF (bande basse y 1920-2400) : {n_bande} px")
