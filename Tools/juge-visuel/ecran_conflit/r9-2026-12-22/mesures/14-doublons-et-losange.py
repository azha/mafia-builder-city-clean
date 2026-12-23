#!/usr/bin/env python3
# 14 - (a) etat « ce qui est rentre » : combien de repliques et de CTA simultanement ?
#      (b) losange dore sous la jauge, absent de la maquette (attribution HUD/corps indecidable).
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
cho = Image.open(R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
c63 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png").convert("RGB")
print("histo", his.size, " choisi", cho.size, " p2400", cap.size, " ref", ref.size, " c63", c63.size)

print("\n=== (a) CADRES DE BOUTON PLEINE LARGEUR (dores OU gris), par image ===")


def cadres(im, y0, y1):
    out = []
    for y in range(y0, y1):
        n = 0
        for x in range(60, 1020, 2):
            p = im.getpixel((x, y))
            dore = p[0] > 70 and p[0] > p[2] + 25
            gris = p[0] > 90 and abs(p[0] - p[2]) < 30 and p[2] > p[0] - 30
            if dore or gris:
                n += 1
        if n > 400:
            out.append(y)
    runs = []
    for y in out:
        if runs and y - runs[-1][1] <= 8:
            runs[-1][1] = y
        else:
            runs.append([y, y])
    return runs


for nom, im, y0, y1 in [("histo", his, 1700, 2400), ("choisi", cho, 1700, 2400),
                        ("c63 (date)", c63, 1700, 2102), ("ref 59", ref, 1700, 2102)]:
    r = cadres(im, y0, y1)
    paires = len(r) // 2
    print(f"  {nom:11s} traits pleine largeur : {[tuple(t) for t in r]}  -> {paires} cadre(s) de bouton")

print("\n=== (a2) LIGNES EN ITALIQUE CLAIRE (repliques) ===")
for nom, im, y0, y1 in [("histo", his, 1700, 2250), ("choisi", cho, 2100, 2250),
                        ("c63 (date)", c63, 1750, 1950), ("ref 59", ref, 1750, 1950)]:
    rs = []
    for y in range(y0, y1):
        n = sum(1 for x in range(50, 1030, 2) if im.getpixel((x, y))[0] > 110)
        if n > 40:
            rs.append(y)
    runs = []
    for y in rs:
        if runs and y - runs[-1][1] <= 14:
            runs[-1][1] = y
        else:
            runs.append([y, y])
    print(f"  {nom:11s} blocs de texte clair : {[tuple(t) for t in runs]}")

print("\n=== (b) LOSANGE DORE SOUS LA JAUGE (capture) / rien dans la maquette ===")
for nom, im, y0, y1 in [("p2400", cap, 190, 260), ("ref 59", ref, 190, 260)]:
    px = [(x, y) for y in range(y0, y1) for x in range(480, 600)
          if im.getpixel((x, y))[0] > 90 and im.getpixel((x, y))[0] > im.getpixel((x, y))[2] + 40]
    if px:
        xs = [p[0] for p in px]
        ys = [p[1] for p in px]
        print(f"  {nom}  encre doree x[{min(xs)}..{max(xs)}] y[{min(ys)}..{max(ys)}] "
              f"({max(xs)-min(xs)+1}x{max(ys)-min(ys)+1} px, {len(px)} px) ; "
              f"haut du corps a y={504 if nom=='p2400' else 434}")
    else:
        print(f"  {nom}  aucune encre doree entre y={y0} et {y1}")
