#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m2 — les trois compteurs : boîtes, plaque interne derrière le chiffre, encres.

Contrôle positif : la LARGEUR d'une boîte de compteur (~310 px) doit être ~égale réf/jeu.
Contrôle négatif : l'écart entre la médiane du FOND de boîte et la médiane de la PLAQUE
interne doit être non nul sur la référence — sinon le détecteur de plaque ne discrimine pas.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
CAP = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E10_Filire_1080x2400.png'
# bandes verticales des compteurs mesurées par m1
BANDES = {'REF': (679, 792), 'CAP': (720, 834)}


def mediane(im, x0, y0, x1, y1):
    px = im.load()
    v = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    v.sort(key=lambda p: sum(p))
    return v[len(v) // 2]


def colonnes_bord(im, y, x0=30, x1=1050, seuil=38):
    px = im.load()
    out = []
    for x in range(x0, x1):
        if sum(px[x, y]) / 3 > seuil:
            if out and x - out[-1][1] <= 1:
                out[-1][1] = x
            else:
                out.append([x, x])
    return [(a, b) for a, b in out]


for nom, chemin, (yh, yb) in [('REF cadre140', REF, BANDES['REF']), ('CAP 2400', CAP, BANDES['CAP'])]:
    im = Image.open(chemin).convert('RGB')
    print(f'== {nom}  taille={im.size[0]}x{im.size[1]}')
    ymil = (yh + yb) // 2
    bords = colonnes_bord(im, yh + 1)          # sur le bord HAUT des boîtes
    print('   bords verticaux sur la rangée du bord haut :', bords)
    # profil de luminance au centre vertical d'une boîte, pour voir la plaque interne
    px = im.load()
    print('   hauteur de boîte :', yb - yh + 1)
    for i, (a, b) in enumerate(bords):
        if b - a < 50:
            continue
        print(f'   boîte {i}: x {a}..{b}  largeur {b-a+1}')
        fond = mediane(im, a + 8, yh + 6, a + 26, yb - 6)
        print(f'      fond (bande gauche, 18x{yb-yh-11}) = {fond}')
    # plaque interne : balayage horizontal à 1/3 de la hauteur (au-dessus du chiffre)
    yq = yh + (yb - yh) // 4
    seq = [round(sum(px[x, yq]) / 3) for x in range(bords[0][0], bords[0][1] + 1)]
    print(f'   profil L à y={yq} dans la boîte 0 (pas de 10) :', seq[::10])
