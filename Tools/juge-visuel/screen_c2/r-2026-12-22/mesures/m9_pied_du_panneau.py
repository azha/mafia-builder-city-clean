#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m9 — le pied du panneau : le cadre or se referme-t-il, et à quelle force ?

Mes trois premiers détecteurs (est_or, L>60, r>90) sont AVEUGLES sous L≈60 : ils ont fait
conclure « aucun bord bas », qui était faux. Critère ici : **chaud et au-dessus du fond
LOCAL** — r > b + 4 et L > L(fond de la même rangée, x=300) + 6. Et on regarde l'image
éclaircie ×5 avant de conclure (crop écrit par ce script).

Contrôle positif : la référence doit sortir avec son bord bas connu (y 2076-2078).
Contrôle négatif : une rangée au milieu de la boîte de chaîne (vide) ne doit PAS sortir.
"""
from PIL import Image, ImageEnhance

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
P = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/'


def lum(p):
    return sum(p) / 3


def rel(p):
    def f(c):
        c /= 255
        return c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(p[0]) + 0.7152 * f(p[1]) + 0.0722 * f(p[2])


def contraste(a, b):
    la, lb = rel(a), rel(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)


def bord_bas(im, nom, y0, y1):
    px = im.load()
    w = im.size[0]
    trouve = []
    for y in range(y0, y1):
        # fond local = le MÊME x, 40 px plus haut (jamais la rangée testée : c'est ce
        # qui avait fait rater le bord bas connu de la référence au premier essai)
        n = sum(1 for x in range(120, 960, 4)
                if px[x, y][0] > px[x, y][2] + 4 and lum(px[x, y]) > lum(px[x, y - 40]) + 6)
        if n > 150:
            if trouve and y - trouve[-1][1] <= 2:
                trouve[-1][1] = y
            else:
                trouve.append([y, y])
    print(f'   {nom} : rangées « chaudes et plus claires que le fond local » : '
          f'{[(a, b) for a, b in trouve]}')
    return trouve


for nom, chemin, (y0, y1), ymil in [
        ('REF cadre140', REF, (2047, 2101), 1200),
        ('CAP 2400', P + 'E10_Filire_1080x2400.png', (2053, 2399), 1400),
        ('CAP 1920', P + 'E10_Filire_1080x1920.png', (1573, 1919), 1000)]:
    im = Image.open(chemin).convert('RGB')
    px = im.load()
    print(f'== {nom} taille={im.size[0]}x{im.size[1]}')
    b = bord_bas(im, 'pied du panneau', y0, y1)
    print(f'   contrôle négatif (rangée vide y={ymil}) :', end=' ')
    bord_bas(im, f'y {ymil}', ymil, ymil + 3)
    if b:
        yb = b[-1][0]
        print(f'   bord bas retenu y={yb} : couleur {px[540, yb]} contre fond {px[540, yb-40]} '
              f'⇒ contraste {contraste(px[540, yb], px[540, yb-40]):.2f}:1')
    # force du montant gauche, du haut du panneau vers le bas
    xg = 22 if 'REF' in nom else 19
    ech = [(y, px[xg, y]) for y in range(y0 - 400, y1, 60)]
    print('   montant gauche (y, RGB) :', ech)
