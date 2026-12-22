#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""10 — FOND du panneau : la CSS canon superpose au dégradé linéaire DEUX voiles
radiaux translucides —
  radial-gradient(72% 40% at 50% 22%, rgba(217,171,78,.15), transparent 66%)   [or, haut]
  radial-gradient(90% 60% at 50% 96%, rgba(127,212,217,.07), transparent 70%)  [cyan, bas]
  linear-gradient(178deg, #111823 0%, #0b1016 54%, #0d0f10 100%)
Un voile translucide est exactement ce qu'un changement d'espace de mélange
(navigateur sRGB / client linéaire) fait disparaître. On le mesure donc sur le
PIXEL RÉSULTANT, le long de la bande de marge gauche du panneau (entre le cerne
et le bord de .elast), qui n'est couverte par aucune boîte.

Contrôle POSITIF : le bas du dégradé linéaire (#0d0f10) doit être atteint dans
les deux images.
Contrôle NÉGATIF : la bande doit VARIER le long de y (sinon on mesure un aplat
et le dégradé n'est pas là du tout — ce serait le finding).
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
F = [('REF   ', os.path.join(R, 'reference-1080x2102.png'), 21, 460, 1610, 30, 46),
     ('J03_24', os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'), 18, 529, 1680, 27, 44),
     ('J05_24', os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'), 18, 529, 1680, 27, 44)]


def med(px, x0, x1, y):
    v = [px[x, y] for x in range(x0, x1)]
    n = len(v) // 2
    return (sorted(c[0] for c in v)[n], sorted(c[1] for c in v)[n], sorted(c[2] for c in v)[n])


print('=' * 92)
print('10 — FOND DU PANNEAU : profil de la marge gauche (aucune boîte ne la couvre)')
print('=' * 92)
prof = {}
for k, p, cx, cy, H, xa, xb in F:
    im = Image.open(p).convert('RGB')
    print('OUVERT %-7s %-36s %s   marge x=%d..%d' % (k, os.path.basename(p)[:36], im.size, xa, xb))
    px = im.load()
    s = []
    for frac in [i / 20.0 for i in range(1, 20)]:
        y = cy + int(H * frac)
        s.append((frac, med(px, xa, xb, y)))
    prof[k] = s

print('\n  %% de la hauteur du panneau  |   REF            |   J03_24         |   J05_24')
for i, (frac, _) in enumerate(prof['REF   ']):
    row = '   %4.0f %%                      ' % (frac * 100)
    for k in ('REF   ', 'J03_24', 'J05_24'):
        c = prof[k][i][1]
        row += '| %-16s ' % ('(%3d,%3d,%3d)' % c)
    print(row)

print('\n--- écart REF vs J03 par canal, le long du profil ---')
w = max(max(abs(prof['REF   '][i][1][j] - prof['J03_24'][i][1][j]) for j in range(3))
        for i in range(len(prof['REF   '])))
for i, (frac, c) in enumerate(prof['REF   ']):
    d = tuple(prof['J03_24'][i][1][j] - c[j] for j in range(3))
    print('   %4.0f %%  réf=%-14s jeu=%-14s  delta=(%+d,%+d,%+d)  max=%d  %s'
          % (frac * 100, '(%d,%d,%d)' % c, '(%d,%d,%d)' % prof['J03_24'][i][1], d[0], d[1], d[2],
             max(abs(v) for v in d), 'ÉGAL' if max(abs(v) for v in d) <= 6 else 'ÉCART'))
print('\n   écart MAXIMAL sur tout le profil : %d /255' % w)

print('\nCONTRÔLE POSITIF — bas du dégradé linéaire = #0d0f10 (13,15,16) :')
for k in ('REF   ', 'J03_24'):
    print('   [%s] à 95 %% : %s' % (k, prof[k][-1][1]))
print('\nCONTRÔLE NÉGATIF — la bande doit VARIER (sinon pas de dégradé du tout) :')
for k in ('REF   ', 'J03_24'):
    vals = [p[1] for p in prof[k]]
    amp = tuple(max(v[j] for v in vals) - min(v[j] for v in vals) for j in range(3))
    print('   [%s] amplitude du profil = %s  => %s'
          % (k, amp, 'VARIE' if max(amp) >= 4 else 'APLAT — le dégradé manque'))
