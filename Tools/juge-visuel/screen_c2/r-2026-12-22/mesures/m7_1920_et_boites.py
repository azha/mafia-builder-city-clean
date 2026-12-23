#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m7 — (a) la capture 1080x1920 : mêmes parties, mêmes tailles d'encre, rien de coupé ;
        (b) le modelé des boîtes (vignettage interne) réf vs jeu.

Contrôle positif : les hauteurs d'encre doivent être les MÊMES en 1920 qu'en 2400 (même
densité de pixels, 1080 px de large des deux côtés) — si elles diffèrent, c'est la capture
qui redimensionne, pas la maquette.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
P = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/'
SEUIL = 60


def lum(p):
    return sum(p) / 3


def lignes(im, nom, x0, y0, x1, y1):
    px = im.load()
    runs = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > SEUIL)
        if n >= 3:
            if runs and y - runs[-1][1] <= 2:
                runs[-1][1] = y
            else:
                runs.append([y, y])
    r = [(a, b, b - a + 1) for a, b in runs if b - a >= 3]
    print(f'   [{nom}] lignes (début, fin, hauteur) : {r}')


for nom, chemin, b in [
        ('CAP 2400', P + 'E10_Filire_1080x2400.png',
         {'plaque': (60, 543, 1020, 679), 'compteur1': (48, 723, 358, 831),
          'chaine': (60, 871, 1020, 1647), 'geste': (60, 1961, 1020, 2048)}),
        ('CAP 1920', P + 'E10_Filire_1080x1920.png',
         {'plaque': (60, 443, 1020, 579), 'compteur1': (48, 623, 358, 730),
          'chaine': (60, 771, 1020, 1167), 'geste': (60, 1481, 1020, 1568)})]:
    im = Image.open(chemin).convert('RGB')
    print(f'== {nom} taille={im.size[0]}x{im.size[1]}')
    for k, v in b.items():
        lignes(im, k, *v)

print('\n-- modelé interne des boîtes (L du bord vers le centre, hors encre) --')
for nom, chemin, boite in [('REF cadre140 chaîne', REF, (60, 828, 1020, 1610)),
                           ('CAP 2400 chaîne', P + 'E10_Filire_1080x2400.png', (60, 871, 1020, 1647))]:
    px = Image.open(chemin).convert('RGB').load()
    x0, y0, x1, y1 = boite
    ym = (y0 + y1) // 2 - 180   # bien au-dessus de la phrase
    print(f'   {nom:22s} L à x = bord+2,+8,+20,+60,+200 : '
          f'{[round(lum(px[x0+d, ym])) for d in (2, 8, 20, 60, 200)]}   '
          f'L à y = haut+2,+8,+20,+60 (x milieu) : '
          f'{[round(lum(px[(x0+x1)//2, y0+d])) for d in (2, 8, 20, 60)]}')
