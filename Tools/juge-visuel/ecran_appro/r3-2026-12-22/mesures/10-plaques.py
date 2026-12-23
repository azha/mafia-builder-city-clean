#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Les deux plaques de titre de la capture, mesurées par leur FILET de bas (pas à l'œil).

usage : 10-plaques.py <cadre-48.png> <cadre-154.png>
Le 09 prenait des bornes approchées (665 / 1330) : ici le filet est trouvé par balayage.
CONTRÔLE POSITIF : les deux cadres de la maquette (48 et 154) doivent donner la MÊME hauteur
de plaque — c'est la même règle `.appr6 .entete`.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, CAP

r48 = ouvrir(sys.argv[1])
r154 = ouvrir(sys.argv[2])
c24 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
c19 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x1920.png"))


def filet(im, y0, y1, x=540):
    """Le filet de bas de plaque : la ligne la plus claire de la zone, et son épaisseur."""
    best = max(range(y0, y1), key=lambda y: im.getpixel((x, y))[0])
    ep = [y for y in range(y0, y1) if im.getpixel((x, y))[0] >= im.getpixel((x, best))[0] - 10]
    return best, len(ep), mediane_fenetre(im, x, best, 0)


cas = [
    ("ref48   plaque « Commander… »", r48, 434, 590, 620),
    ("ref154  plaque « La chaîne »  ", r154, 434, 590, 620),
    ("cap2400 plaque « Commander… »", c24, 504, 660, 690),
    ("cap2400 plaque « La chaîne »  ", c24, 1164, 1315, 1345),
    ("cap1920 plaque « Commander… »", c19, 403, 560, 590),
]
for nom, im, haut, y0, y1 in cas:
    y, ep, col = filet(im, y0, y1)
    print(f"  {nom} : haut={haut} ; filet à y={y} (ép.≈{ep} px, {col}) ⇒ hauteur de plaque = {y-haut} px "
          f"({(y-haut)/3.6:.1f} CSS)")

print("\n=== bord gauche du filet (traverse-t-il toute la largeur ?) ===")
for nom, im, y in (("ref48  ", r48, 605), ("ref154 ", r154, 605), ("cap2400 p1", c24, 674), ("cap2400 p2", c24, 1328)):
    xs = [x for x in range(0, 1080) if im.getpixel((x, y))[0] > 40]
    print(f"  {nom} y={y} : x {xs[0]}..{xs[-1]} (l={xs[-1]-xs[0]+1}) couleur={mediane_fenetre(im, 540, y, 0)}")

print("\n=== aplat des plaques et du fond, à 3 px de tout bord ===")
for nom, im, pts in (("ref48  ", r48, [(540, 460), (540, 580)]),
                     ("ref154 ", r154, [(540, 460), (540, 580)]),
                     ("cap2400", c24, [(540, 530), (540, 650), (540, 1190), (540, 1310)])):
    print(f"  {nom} " + "  ".join(f"y{y}={mediane_fenetre(im, x, y, 5)}" for x, y in pts))
