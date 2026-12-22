#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""13 — HALO, mesure DISCRIMINANTE : profil HORIZONTAL à mi-hauteur des chiffres,
du bord intérieur de .fen jusqu'au premier glyphe.

Pourquoi horizontal : la mesure verticale du script 11 porte deux confusions —
(a) sous la ligne de base on entre dans les rangs du libellé, et (b) l'écart E5
descend les chiffres de 6 px, donc réf et jeu n'entrent pas dans le libellé à la
même distance. À mi-hauteur des chiffres, à gauche du premier glyphe, il n'y a
NI libellé NI décalage vertical : une seule variable, la distance à l'encre.

On teste aussi l'hypothèse « l'effet porte sur le BLOC, pas sur le glyphe » :
si la levée suit la distance au CENTRE de la fenêtre plutôt qu'à l'encre, ce
n'est pas une lueur de texte.

Contrôle POSITIF : le fond (5e centile de .fen) tombe sur #0a0e16 à ≤ 3/255
dans les deux images (vérifié au script 11).
Contrôle NÉGATIF : au ras du bord intérieur de .fen, loin de tout glyphe, les
deux images doivent se rejoindre si la lueur est bien une lueur de TEXTE.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = {'REF': os.path.join(R, 'reference-1080x2102.png'),
     'J03': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png')}
# .fen intérieurs ; x du 1er et du dernier glyphe ; y de mi-hauteur des chiffres
C = {
    'REF': dict(bg=(9, 13, 22), ymid=720,
                f1=(55, 356), g1=(153, 258), f3=(723, 1024), g3=(838, 905),
                f2=(389, 690), g2=(504, 571), ych=(701, 739)),
    'J03': dict(bg=(13, 14, 23), ymid=794,
                f1=(52, 355), g1=(154, 253), f3=(724, 1027), g3=(843, 908),
                f2=(388, 691), g2=(518, 562), ych=(776, 813)),
}


def colmed(px, cx, y, rh=4):
    v = [px[cx, yy] for yy in range(y - rh, y + rh + 1)]
    n = len(v) // 2
    return (sorted(c[0] for c in v)[n], sorted(c[1] for c in v)[n], sorted(c[2] for c in v)[n])


def lev(c, bg):
    return (c[0] - bg[0], c[1] - bg[1], c[2] - bg[2])


print('=' * 96)
print("13 — HALO : profil HORIZONTAL à mi-hauteur des chiffres (ni libellé, ni décalage E5)")
print('=' * 96)
ims = {}
for k, p in P.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-4s %-36s %s' % (k, os.path.basename(p)[:36], im.size))
    ims[k] = (im, im.load())

print('\n--- A. à GAUCHE du premier chiffre (levée R/G/B) ---')
print('  dist.  |  compteur 1 : réf / jeu          |  compteur 3 : réf / jeu')
for d in (2, 4, 6, 8, 12, 16, 20, 25, 30, 40):
    row = '  %3d px | ' % d
    for gk, fk in (('g1', 'f1'), ('g3', 'f3')):
        cells = []
        for k in ('REF', 'J03'):
            c = C[k]; im, px = ims[k]
            x = c[gk][0] - d
            cells.append('%+d/%+d/%+d' % lev(colmed(px, x, c['ymid']), c['bg'])
                         if x > c[fk][0] + 1 else '   (hors fen) ')
        row += '%-16s %-16s | ' % (cells[0], cells[1])
    print(row)

print('\n--- B. à DROITE du dernier glyphe ---')
print('  dist.  |  compteur 1 : réf / jeu          |  compteur 3 : réf / jeu')
for d in (2, 4, 6, 8, 12, 16, 20, 25, 30, 40):
    row = '  %3d px | ' % d
    for gk, fk in (('g1', 'f1'), ('g3', 'f3')):
        cells = []
        for k in ('REF', 'J03'):
            c = C[k]; im, px = ims[k]
            x = c[gk][1] + d
            cells.append('%+d/%+d/%+d' % lev(colmed(px, x, c['ymid']), c['bg'])
                         if x < c[fk][1] - 1 else '   (hors fen) ')
        row += '%-16s %-16s | ' % (cells[0], cells[1])
    print(row)

print('\n--- C. CONTRÔLE NÉGATIF : au ras du bord intérieur de .fen, loin de tout glyphe ---')
for fk in ('f1', 'f3'):
    for k in ('REF', 'J03'):
        c = C[k]; im, px = ims[k]
        x = c[fk][0] + 4
        print('   [%s] %s  x=%d : levée=%s' % (k, fk, x, lev(colmed(px, x, c['ymid']), c['bg'])))

print('\n--- D. hypothèse « effet sur le BLOC » : levée au centre de .fen à mi-hauteur,')
print('       et à 25 %% / 75 %% de la largeur, pour le compteur 3 (sans encre à ces x) ---')
for k in ('REF', 'J03'):
    c = C[k]; im, px = ims[k]
    x0, x1 = c['f3']
    for f in (0.08, 0.16, 0.84, 0.92):
        x = int(x0 + (x1 - x0) * f)
        print('   [%s] x=%d (%.0f %% de la fenêtre) : levée=%s' % (k, x, f * 100, lev(colmed(px, x, c['ymid']), c['bg'])))

print('\n--- E. le compteur 2 : « 01 » en réf, « — » en jeu (pas d\'homologue de glyphe,')
print('       mais la FENÊTRE est l\'homologue) : étendue de l\'encre et du halo ---')
for k in ('REF', 'J03'):
    c = C[k]; im, px = ims[k]
    x0, x1 = c['f2']
    cx = (c['g2'][0] + c['g2'][1]) // 2
    # extension VERTICALE au centre du glyphe, bornée AVANT le libellé
    ylo, yhi = c['ych'][0] - 50, c['ych'][1] + 10
    for s, nom in ((90, 'encre forte'), (40, 'halo fort'), (12, 'halo faible')):
        ys = [y for y in range(ylo, yhi)
              if max(abs(v) for v in lev(colmed(px, cx, y, 3), c['bg'])) > s]
        print('   [%s] seuil>%2d : y=%s  h=%s' % (k, s, (min(ys), max(ys)) if ys else None,
                                                  (max(ys) - min(ys) + 1) if ys else 0))
    # extension HORIZONTALE à mi-hauteur
    for s in (90, 40, 12):
        xs = [x for x in range(x0 + 2, x1 - 2)
              if max(abs(v) for v in lev(colmed(px, x, c['ymid']), c['bg'])) > s]
        print('   [%s] seuil>%2d : x=%s  l=%s  (glyphe x=%d..%d, l=%d)'
              % (k, s, (min(xs), max(xs)) if xs else None, (max(xs) - min(xs) + 1) if xs else 0,
                 c['g2'][0], c['g2'][1], c['g2'][1] - c['g2'][0] + 1))
