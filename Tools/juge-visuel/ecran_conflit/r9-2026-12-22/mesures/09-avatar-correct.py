#!/usr/bin/env python3
# 09 - Silhouette de l'avatar : la teinte du DISQUE est prise par histogramme A L'INTERIEUR
#      du cercle (le script 08 avait echantillonne le parchemin dans un coin de la bbox).
#      Controle positif : le disque doit sortir identique dans les deux images.
#      Controle negatif : la meme mesure sur le parchemin doit donner 0 px d'encre.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)

CERCLE = {"ref": (89, 679, 211, 800), "cap": (90, 750, 212, 871)}

for nom, im in [("ref", ref), ("cap", cap)]:
    x0, y0, x1, y1 = CERCLE[nom]
    cx, cy, r = (x0 + x1) / 2.0, (y0 + y1) / 2.0, (x1 - x0) / 2.0 - 5
    dedans = [(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)
              if (x - cx) ** 2 + (y - cy) ** 2 <= r * r]
    h = {}
    for x, y in dedans:
        p = im.getpixel((x, y))
        h[p] = h.get(p, 0) + 1
    disque = max(h.items(), key=lambda kv: kv[1])
    print(f"\n{nom}  cercle x[{x0}..{x1}] y[{y0}..{y1}]  px dans le cercle={len(dedans)}")
    print(f"{nom}  teinte dominante DU DISQUE = {disque[0]}  ({100.0*disque[1]/len(dedans):.1f} % du disque)")
    d = disque[0]
    enc = [(x, y) for x, y in dedans if d[0] - im.getpixel((x, y))[0] > 10]
    print(f"{nom}  AIRE de la silhouette = {len(enc)} px  ({100.0*len(enc)/len(dedans):.1f} % du disque)")
    xs = [p[0] for p in enc]
    ys = [p[1] for p in enc]
    print(f"{nom}  bbox silhouette x[{xs[0] if False else min(xs)-x0}..{max(xs)-x0}] "
          f"y[{min(ys)-y0}..{max(ys)-y0}] (coordonnees relatives au cercle)")
    print(f"{nom}  profil : rangee -> [x min..x max] relatif, nb de morceaux")
    for yy in range(y0, y1 + 1, 5):
        row = sorted(x for x, y in enc if y == yy)
        if not row:
            print(f"   y={yy-y0:3d}  -")
            continue
        morceaux = 1 + sum(1 for i in range(1, len(row)) if row[i] - row[i - 1] > 3)
        print(f"   y={yy-y0:3d}  x[{row[0]-x0:3d}..{row[-1]-x0:3d}] larg={row[-1]-row[0]+1:3d}"
              f"  px={len(row):3d}  morceaux={morceaux}")
    # controle negatif : meme seuil sur une fenetre de parchemin nu
    nus = [im.getpixel((x, y)) for y in range(y0 + 10, y0 + 40) for x in range(x1 + 15, x1 + 25)]
    dn = sum(1 for p in nus if d[0] - p[0] > 10)
    print(f"{nom}  CONTROLE NEGATIF : parchemin nu a droite du cercle -> {dn}/{len(nus)} px d'encre (attendu 0)")
