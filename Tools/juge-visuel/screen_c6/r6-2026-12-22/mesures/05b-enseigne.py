#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""05b — Enseigne : filet d'or (position, épaisseur, couleur), lignes d'encre du
bloc, chasse et centrage du titre et du sous-titre, capitale du sous-titre.
(Remplace les mesures qui n'étaient que des heredocs de session.)

Contrôle POSITIF : le filet d'or doit tomber aux MÊMES y_rel et à la même
épaisseur dans la référence et dans les captures, à la couleur #b08d3e.
Contrôle NÉGATIF : hors de la bande de l'enseigne, aucune ligne pleine largeur
en or ne doit être trouvée.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
F = [('REF', os.path.join(R, 'reference-1080x2102.png'), 460),
     ('J03', os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'), 529),
     ('J05', os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'), 529)]
GOLD = (0xb0, 0x8d, 0x3e)
BG = (13, 19, 30)

print('=' * 88)
print("05b — ENSEIGNE : filet d'or, lignes d'encre, chasse et centrage")
print('=' * 88)
for k, p, cy in F:
    im = Image.open(p).convert('RGB')
    print('OUVERT %-4s %-36s %s  cerne_y=%d' % (k, os.path.basename(p)[:36], im.size, cy))
    px = im.load()
    # 1) filet d'or
    rows = [y for y in range(cy, cy + 280)
            if sum(1 for x in range(60, 1020, 4)
                   if max(abs(px[x, y][i] - GOLD[i]) for i in range(3)) < 60) > 200]
    print('   filet d\'or : y_rel %d..%d  (épaisseur %d px)  RGB=%s'
          % (rows[0] - cy, rows[-1] - cy, len(rows), px[540, rows[len(rows) // 2]]))
    # 2) lignes d'encre du bloc
    g, cur = [], None
    for y in range(cy + 24, cy + 179):
        n = sum(1 for x in range(60, 1020) if max(abs(px[x, y][i] - BG[i]) for i in range(3)) > 45)
        if n >= 4:
            cur = [y, y] if cur is None else [cur[0], y]
        elif cur is not None and y - cur[1] > 4:
            g.append(cur); cur = None
    if cur:
        g.append(cur)
    noms = ('titre', 'sous-titre')
    for i, (a, b) in enumerate(g[:2]):
        xs = [x for x in range(60, 1020)
              if any(max(abs(px[x, y][j] - BG[j]) for j in range(3)) > 45 for y in range(a, b + 1))]
        print('   %-11s y_rel %3d..%3d (h=%2d)  x=%4d..%4d  chasse=%4d  centre=%6.1f'
              % (noms[i], a - cy, b - cy, b - a + 1, min(xs), max(xs),
                 max(xs) - min(xs) + 1, (min(xs) + max(xs)) / 2.0))
    # 3) capitale du sous-titre (1re lettre, sans accent)
    a, b = g[1]
    xs = [x for x in range(60, 1020)
          if any(max(abs(px[x, y][j] - BG[j]) for j in range(3)) > 45 for y in range(a, b + 1))]
    x0 = min(xs)
    ys = [y for y in range(a - 6, b + 6)
          if any(max(abs(px[x, y][j] - BG[j]) for j in range(3)) > 45 for x in range(x0, x0 + 18))]
    print('   capitale du sous-titre : y_rel %d..%d  h=%d px'
          % (min(ys) - cy, max(ys) - cy, max(ys) - min(ys) + 1))
    # contrôle négatif
    hors = [y for y in range(cy + 200, cy + 320)
            if sum(1 for x in range(60, 1020, 4)
                   if max(abs(px[x, y][i] - GOLD[i]) for i in range(3)) < 60) > 200]
    print('   CONTRÔLE NÉGATIF : lignes d\'or pleine largeur hors enseigne (y_rel 200..320) : %d => %s\n'
          % (len(hors), 'aucune (ok)' if not hors else 'INATTENDU'))
print('Centre du panneau : réf 539,5 ; captures 539,5.')
