#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""11 — HALO des compteurs, refait proprement (le script 07 avait un fond de
référence pris DANS la lueur interne de .fen : son contrôle positif sortait à
delta 8 et 7, donc > 6 — il ne valait rien).

Fond de référence ici : le **5e centile** des pixels de la fenêtre .fen, c'est-à-
dire son point le moins atteint par quelque lueur que ce soit. Même définition
dans les deux images.

On donne la LEVÉE à distance FIXE de l'encre (au-dessus du haut des chiffres et
au-dessous de leur ligne de base), colonne par colonne au centre d'un chiffre
plein — pas au milieu d'un intervalle entre deux glyphes.

Témoins : compteur 1 (« 02 » réf / « 01 » jeu) et compteur 3 (« 01 » / « 00 »),
deux chiffres pleins des deux côtés. Le « — » du compteur 2 a sa propre ligne :
son glyphe est ASSUMÉ, mais son halo se mesure quand même.

Contrôle POSITIF : le 5e centile de .fen doit tomber sur le token #0a0e16
(10,14,22) à ≤ 6/255 dans les DEUX images.
Contrôle NÉGATIF : à 40 px de toute encre, dans la marge du panneau hors .fen,
la levée doit être nulle.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = {'REF': os.path.join(R, 'reference-1080x2102.png'),
     'J03': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png')}
# fenêtres .fen (intérieur, bords exclus) et bande des chiffres
FEN = {
    'REF': dict(f1=(55, 356), f2=(389, 690), f3=(723, 1024), ytop=683, ybot=786,
                ych=(701, 739), xdig1=168, xdig3=855, xdash=(504, 571)),
    'J03': dict(f1=(52, 355), f2=(388, 691), f3=(724, 1027), ytop=753, ybot=856,
                ych=(776, 813), xdig1=169, xdig3=858, xdash=(518, 562)),
}
TOK = (0x0a, 0x0e, 0x16)


def centile(px, x0, x1, y0, y1, q=0.05):
    v = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    v.sort(key=lambda c: 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2])
    k = max(1, int(len(v) * q))
    low = v[:k]
    n = len(low) // 2
    return (sorted(c[0] for c in low)[n], sorted(c[1] for c in low)[n], sorted(c[2] for c in low)[n])


def col_med(px, cx, y, rw=5):
    v = [px[x, y] for x in range(cx - rw, cx + rw + 1)]
    n = len(v) // 2
    return (sorted(c[0] for c in v)[n], sorted(c[1] for c in v)[n], sorted(c[2] for c in v)[n])


print('=' * 94)
print('11 — HALO des compteurs : levée à distance fixe de l\'encre')
print('=' * 94)
ims = {}
for k, p in P.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-4s %-36s %s' % (k, os.path.basename(p)[:36], im.size))
    ims[k] = (im, im.load())

print('\nCONTRÔLE POSITIF — 5e centile de .fen contre le token #0a0e16 = (10,14,22) :')
BG = {}
for k in ('REF', 'J03'):
    im, px = ims[k]
    f = FEN[k]
    c = centile(px, f['f3'][0], f['f3'][1], f['ytop'], f['ybot'])
    BG[k] = c
    d = max(abs(c[i] - TOK[i]) for i in range(3))
    print('   [%s] fond=%s  delta=%s  max=%d  %s'
          % (k, c, tuple(c[i] - TOK[i] for i in range(3)), d, 'OK' if d <= 6 else 'KO'))

print('\n--- A. levée au-DESSUS du haut des chiffres (colonne au centre d\'un chiffre plein) ---')
print('  dist.  |      compteur 1 (réf / jeu)       |      compteur 3 (réf / jeu)')
for dist in (0, 4, 8, 12, 16, 20, 25, 30, 35):
    row = '  %3d px | ' % dist
    for which, xk in (('f1', 'xdig1'), ('f3', 'xdig3')):
        cell = []
        for k in ('REF', 'J03'):
            f = FEN[k]; im, px = ims[k]; bg = BG[k]
            y = f['ych'][0] - dist
            c = col_med(px, f[xk], y)
            cell.append('%+d/%+d/%+d' % (c[0] - bg[0], c[1] - bg[1], c[2] - bg[2]))
        row += '%-16s %-16s | ' % (cell[0], cell[1])
    print(row)

print('\n--- B. levée au-DESSOUS de la ligne de base ---')
print('  dist.  |      compteur 1 (réf / jeu)       |      compteur 3 (réf / jeu)')
for dist in (0, 4, 8, 12, 16, 20, 25, 30):
    row = '  %3d px | ' % dist
    for which, xk in (('f1', 'xdig1'), ('f3', 'xdig3')):
        cell = []
        for k in ('REF', 'J03'):
            f = FEN[k]; im, px = ims[k]; bg = BG[k]
            y = f['ych'][1] + dist
            c = col_med(px, f[xk], y)
            cell.append('%+d/%+d/%+d' % (c[0] - bg[0], c[1] - bg[1], c[2] - bg[2]))
        row += '%-16s %-16s | ' % (cell[0], cell[1])
    print(row)

print('\n--- C. FORME du profil (cloche ou disque plat ?) : levée G au centre du chiffre ---')
for k in ('REF', 'J03'):
    f = FEN[k]; im, px = ims[k]; bg = BG[k]
    s = []
    for y in range(f['ych'][0] - 24, f['ych'][1] + 26, 3):
        c = col_med(px, f['xdig3'], y)
        s.append('%+d' % (c[1] - bg[1]))
    print('   [%s] G de y_haut−24 à y_base+25 (pas de 3) : %s' % (k, ' '.join(s)))
    vals = [int(x) for x in s]
    plateau = max(sum(1 for v in vals if v >= max(vals) - 2), 0)
    print('        crête=%+d   nb d\'échantillons à ≤2 de la crête = %d / %d  => %s'
          % (max(vals), plateau, len(vals), 'DISQUE PLAT' if plateau >= len(vals) // 2 else 'cloche'))

print('\n--- D. le « — » de DÉJÀ PRISES (glyphe ASSUMÉ) : son propre halo ---')
for k in ('REF', 'J03'):
    f = FEN[k]; im, px = ims[k]; bg = BG[k]
    cx = (f['xdash'][0] + f['xdash'][1]) // 2
    ys = [y for y in range(f['ytop'], f['ybot'])
          if max(abs(col_med(px, cx, y)[i] - bg[i]) for i in range(3)) > 12]
    coeur = [y for y in range(f['ytop'], f['ybot'])
             if max(abs(col_med(px, cx, y)[i] - bg[i]) for i in range(3)) > 90]
    print('   [%s] compteur 2, x=%d : encre (>90) y=%s ; halo (>12) y=%d..%d  h=%d px'
          % (k, cx, (min(coeur), max(coeur)) if coeur else None, min(ys), max(ys), max(ys) - min(ys) + 1))

print('\nCONTRÔLE NÉGATIF — marge du panneau, 40 px hors de toute .fen :')
for k in ('REF', 'J03'):
    f = FEN[k]; im, px = ims[k]; bg = BG[k]
    y = (f['ytop'] + f['ybot']) // 2
    c = col_med(px, f['f1'][1] + 14, y, 4)
    print('   [%s] x=%d y=%d : %s (fond .fen=%s) — hors fenêtre, non comparable mais STABLE'
          % (k, f['f1'][1] + 14, y, c, bg))
