#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""12 — Finitions exigées par la relecture :
 (A) écart titre↔sous-titre mesuré COMPARABLE (bas du titre -> haut de la
     CAPITALE du sous-titre, jamais -> un accent) ;
 (B) l'accent du « À » du sous-titre est-il là dans J03 ? (son absence serait
     un défaut de TEXTE, pas un pixel) ;
 (C) position verticale des chiffres de compteur et écart chiffres↔libellé ;
 (D) taille de la puce de condition.

Contrôle POSITIF : J05 porte le même sous-titre interlettré et son accent est
connu présent (ligne d'encre à y_rel 125) — il sert de témoin interne au client.
Contrôle NÉGATIF : une colonne prise entre deux lettres ne doit porter aucune encre.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
F = {'REF': (os.path.join(R, 'reference-1080x2102.png'), 460),
     'J03': (os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'), 529),
     'J05': (os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'), 529)}
BG_ENS = (13, 19, 30)
BG_FEN = {'REF': (9, 13, 22), 'J03': (13, 14, 23)}
BG_CT = {'REF': (17, 24, 35), 'J03': (13, 22, 34)}


def ink_rows(px, x0, x1, y0, y1, bg, s=45, n=1):
    return [y for y in range(y0, y1)
            if sum(1 for x in range(x0, x1) if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > s) >= n]


def ink_cols(px, x0, x1, y0, y1, bg, s=45, n=1):
    return [x for x in range(x0, x1)
            if sum(1 for y in range(y0, y1) if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > s) >= n]


print('=' * 92)
print('12 — FINITIONS')
print('=' * 92)
ims = {}
for k, (p, cy) in F.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-4s %-36s %s  cerne_y=%d' % (k, os.path.basename(p)[:36], im.size, cy))
    ims[k] = (im, im.load(), cy)

print('\n--- A. titre -> sous-titre, comparable (bas du titre -> haut de la CAPITALE « C ») ---')
TIT = {'REF': (53, 100), 'J03': (64, 110), 'J05': (64, 110)}
for k in ('REF', 'J03', 'J05'):
    im, px, cy = ims[k]
    xs = ink_cols(px, 60, 1020, cy + 120, cy + 155, BG_ENS)
    x0 = min(xs)
    ys = ink_rows(px, x0, x0 + 18, cy + 115, cy + 160, BG_ENS)
    print('   [%s] bas du titre y_rel=%3d ; capitale « C » du sous-titre y_rel=%3d..%3d'
          '  => ÉCART COMPARABLE = %d px' % (k, TIT[k][1], min(ys) - cy, max(ys) - cy, min(ys) - cy - TIT[k][1]))

print('\n--- B. accent du « À » du sous-titre ---')
# le « À » est la seule lettre accentuée ; on cherche, dans la bande AU-DESSUS
# des capitales (y_rel 118..128), la ou les colonnes portant de l'encre.
for k in ('REF', 'J03', 'J05'):
    im, px, cy = ims[k]
    xs = ink_cols(px, 60, 1020, cy + 117, cy + 128, BG_ENS, s=45, n=1)
    g = []
    for x in xs:
        if g and x - g[-1][-1] <= 4:
            g[-1].append(x)
        else:
            g.append([x])
    ys = ink_rows(px, 60, 1020, cy + 112, cy + 130, BG_ENS)
    print('   [%s] encre au-dessus des capitales : %d groupe(s) %s ; 1re ligne d\'encre y_rel=%s'
          % (k, len(g), [(a[0], a[-1]) for a in g], min(ys) - cy if ys else None))

print('\n--- C. chiffres de compteur : position et écart au libellé ---')
CH = {'REF': ((701, 739), (757, 778), 460), 'J03': ((776, 813), (825, 845), 529)}
for k in ('REF', 'J03'):
    (a, b), (la, lb), cy = CH[k]
    print('   [%s] chiffres y_rel %3d..%3d (h=%d) ; libellé y_rel %3d..%3d ; '
          'écart chiffres->libellé = %d px' % (k, a - cy, b - cy, b - a + 1, la - cy, lb - cy, la - b - 1))
print('   delta jeu-réf : haut des chiffres %+d px ; écart au libellé %+d px'
      % ((776 - 529) - (701 - 460), (825 - 813 - 1) - (757 - 739 - 1)))

print('\n--- D. puce « · » de condition : boîte d\'encre ---')
PU = {'REF': (120, 136, 972, 992), 'J03': (104, 120, 1038, 1058)}
for k in ('REF', 'J03'):
    im, px, cy = ims[k]
    x0, x1, y0, y1 = PU[k]
    xs = ink_cols(px, x0, x1, y0, y1, BG_CT[k], s=60)
    ys = ink_rows(px, x0, x1, y0, y1, BG_CT[k], s=60)
    # couleur du coeur de la puce : pixel le plus lumineux de sa boîte d'encre
    pts = [px[x, y] for y in range(min(ys), max(ys) + 1) for x in range(min(xs), max(xs) + 1)]
    coeur = max(pts, key=lambda c: 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2])
    print('   [%s] puce : x=%d..%d (l=%d) y=%d..%d (h=%d)  coeur=%s  token #d9ab4e=(217,171,78)  delta=%d'
          % (k, min(xs), max(xs), max(xs) - min(xs) + 1, min(ys), max(ys), max(ys) - min(ys) + 1,
             coeur, max(abs(coeur[i] - (217, 171, 78)[i]) for i in range(3))))

print('\nCONTRÔLE NÉGATIF — colonne entre deux mots du sous-titre (doit être vide) :')
for k in ('REF', 'J03'):
    im, px, cy = ims[k]
    xs = ink_cols(px, 60, 120, cy + 125, cy + 150, BG_ENS)
    print('   [%s] x=60..120 (avant le sous-titre) : %d colonne(s) d\'encre => %s'
          % (k, len(xs), 'VIDE (ok)' if not xs else 'NON VIDE'))
