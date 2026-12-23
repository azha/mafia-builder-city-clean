#!/usr/bin/env python3
# 12 - Etat « ce qui est rentre » : couleurs des titres, familles de police,
#      rangees « un envoi », structure verticale relevee (et non supposee).
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
c63 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png").convert("RGB")
cho = Image.open(R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png").convert("RGB")
print("histo", his.size, " cadre63", c63.size, " choisi", cho.size)


def plus_clair(im, x0, x1, y0, y1):
    px = [im.getpixel((x, y)) for x in range(x0, x1) for y in range(y0, y1)]
    px.sort(key=lambda p: p[0] + p[1] + p[2])
    return px[-1]


print("\n=== COULEUR DES TITRES (pixel le plus clair de la bande d'encre) ===")
print(f"  jeu   'Le prochain coup'  (bandeau, y551-592) = {plus_clair(his, 50, 470, 551, 593)}")
print(f"  jeu   'Ce qui est rentre' (section, y719-762) = {plus_clair(his, 50, 460, 719, 763)}")
print(f"  maq63 'Ce qui est rentre' (titre,   y478-521) = {plus_clair(c63, 50, 480, 478, 522)}")
print(f"  jeu   'Le prochain coup' dans l'etat coup choisi = {plus_clair(cho, 50, 470, 551, 593)}")
print(f"  maq59 titre (reference nominale, pour memoire) : (240, 223, 196) — script 07")

print("\n=== STRUCTURE VERTICALE RELEVEE : colonne x=540, corps y504..2400 ===")
prev = his.getpixel((540, 504))
for y in range(505, 2400):
    p = his.getpixel((540, y))
    if max(abs(p[i] - prev[i]) for i in range(3)) > 10:
        print(f"  y={y:4d}  {prev} -> {p}")
    prev = p

print("\n=== RANGEES 'un envoi' : fond et hauteur, relevees a x=300 ===")
for nom, im, y0, y1, xcol in [("jeu", his, 1200, 1760, 300), ("maq63", c63, 980, 1600, 300)]:
    fondp = im.getpixel((xcol, y0 - 30))
    ys = [y for y in range(y0, y1)
          if max(abs(im.getpixel((xcol, y))[i] - fondp[i]) for i in range(3)) > 7]
    runs = []
    for y in ys:
        if runs and y - runs[-1][1] <= 3:
            runs[-1][1] = y
        else:
            runs.append([y, y])
    runs = [r for r in runs if r[1] - r[0] > 20]
    print(f"  {nom}  fond autour={fondp}  rangees : " +
          ", ".join(f"y[{a}..{z}] h={z-a+1}" for a, z in runs))
    for a, z in runs[:1]:
        px = [im.getpixel((x, y)) for x in range(300, 420) for y in range(a + 10, z - 10)]
        print(f"  {nom}  fond de la 1re rangee = "
              f"{tuple(sorted(p[c] for p in px)[len(px)//2] for c in range(3))}")
