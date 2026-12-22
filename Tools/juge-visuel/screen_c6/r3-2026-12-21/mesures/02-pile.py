#!/usr/bin/env python3
# 02 - pile verticale : runs de couleur le long d'une colonne => bornes de chaque boite.
# Controle positif : la ligne doree de bas d'enseigne (2 CSS = 7.2 px) doit sortir a 7 px dans
# la REF comme dans la capture (deja vu en 01).
# Controle negatif : la hauteur de .elast, qui DOIT differer (flex:1 sur des hauteurs differentes).
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IM = {
 "REF":      "reference-1080x2102.png",
 "J03_2400": "captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
 "J05_2400": "captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png",
}
XCOL = 62   # dans les boites, 11 px apres leur bord gauche (51), loin de toute frange

def runs(px, x, y0, y1, tol=4):
    out = []
    cur = px[x, y0]; start = y0; acc = [cur]
    for y in range(y0+1, y1):
        p = px[x, y]
        if max(abs(p[0]-cur[0]), abs(p[1]-cur[1]), abs(p[2]-cur[2])) <= tol:
            acc.append(p)
        else:
            n = len(acc)
            med = tuple(sorted(c[i] for c in acc)[n//2] for i in range(3))
            out.append((start, y-1, y-start, med))
            start = y; cur = p; acc = [p]
    n = len(acc)
    med = tuple(sorted(c[i] for c in acc)[n//2] for i in range(3))
    out.append((start, y1-1, y1-start, med))
    return out

for name, rel in IM.items():
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    w, h = im.size
    print(f"=== {name} {os.path.basename(p)} taille={w}x{h}  colonne x={XCOL}")
    for a, b, n, med in runs(im.load(), XCOL, 0, h):
        if n >= 3:
            print(f"   y {a:5d}..{b:5d}  n={n:5d}  rgb={med}")
    print()
