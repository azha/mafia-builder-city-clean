#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""/!\\ SES MESURES DE HALO SONT A ECARTER — son controle positif de fond ECHOUE
(delta 8 et 7 /255 > 6) : le fond de reference y est pris DANS la lueur interne
de .fen. Le halo est mesure proprement par 11-halo.py (fond au 5e centile) puis,
de facon DISCRIMINANTE, par 13-halo-horizontal.py — seul profil sans les rangs du
libelle ni le decalage vertical de l'ecart E4. Les mesures de numerateur et de
denominateur de ce script, elles, restent bonnes.

07 — Compteurs : (A) encre du numérateur et du dénominateur,
(B) profil VERTICAL du halo au travers des chiffres, mesuré en LEVÉE au-dessus
du fond d'aplat de la fenêtre (#0a0e16), (C) étendue du halo.

Témoin : on compare le compteur 3 (« 01 » réf / « 00 » jeu), deux chiffres
pleins dans les deux images — PAS le compteur 2, dont le « — » est un écart
ASSUMÉ et ne serait pas l'homologue.

Contrôle POSITIF : le fond de la fenêtre loin de toute encre doit tomber sur
#0a0e16 dans les deux images.
Contrôle NÉGATIF : le profil pris entre deux fenêtres (hors .fen) doit être plat.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = {
    'REF': os.path.join(R, 'reference-1080x2102.png'),
    'J03': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'),
}
#            fen3 (x0,x1)      bande chiffres    fen (y0,y1)   bande libellé
BOX = {
    'REF': dict(fen3=(721, 1026), ych=(701, 741), yfen=(681, 788), ylib=(757, 780), fen1=(53, 358)),
    'J03': dict(fen3=(722, 1029), ych=(776, 817), yfen=(751, 858), ylib=(825, 848), fen1=(50, 357)),
}
TOK_FEN = (0x0a, 0x0e, 0x16)


def ink_extent(px, x0, x1, y0, y1, bg, seuil, minn=2):
    ys = [y for y in range(y0, y1 + 1)
          if sum(1 for x in range(x0, x1 + 1)
                 if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > seuil) >= minn]
    return (min(ys), max(ys), max(ys) - min(ys) + 1) if ys else None


print('=' * 96)
print('07 — COMPTEURS : numérateur/dénominateur et halo (témoin : compteur 3)')
print('=' * 96)
ims = {}
for k, p in P.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-5s %-36s %s' % (k, os.path.basename(p)[:36], im.size))
    ims[k] = (im, im.load())

print('\nCONTRÔLE POSITIF — fond de .fen loin de toute encre (token #0a0e16) :')
FOND = {}
for k in ('REF', 'J03'):
    im, px = ims[k]
    b = BOX[k]
    y = b['yfen'][0] + 8
    vals = [px[x, y] for x in range(b['fen3'][0] + 10, b['fen3'][0] + 60)]
    n = len(vals) // 2
    c = (sorted(v[0] for v in vals)[n], sorted(v[1] for v in vals)[n], sorted(v[2] for v in vals)[n])
    FOND[k] = c
    print('   [%s] y=%d  fond=%s  token=%s  delta=%s' %
          (k, y, c, TOK_FEN, tuple(c[i] - TOK_FEN[i] for i in range(3))))

print('\n--- A. compteur 1 : groupes de glyphes (écart d\'encre > 90/255) ---')
for k in ('REF', 'J03'):
    im, px = ims[k]
    b = BOX[k]; y0, y1 = b['ych'][0] - 10, b['ych'][1] + 10
    x0, x1 = b['fen1']
    bg = FOND[k]
    cols = [x for x in range(x0, x1 + 1)
            if any(max(abs(px[x, y][i] - bg[i]) for i in range(3)) > 90 for y in range(y0, y1 + 1))]
    g = []
    for x in cols:
        if g and x - g[-1][-1] <= 3:
            g[-1].append(x)
        else:
            g.append([x])
    print('  [%s]' % k)
    for grp in g:
        e = ink_extent(px, grp[0], grp[-1], y0, y1, bg, 90)
        print('      x=%4d..%4d (l=%3d)  encre y=%4d..%4d  h=%3d'
              % (grp[0], grp[-1], grp[-1] - grp[0] + 1, e[0], e[1], e[2]))

print('\n--- B. profil VERTICAL du halo, colonne au centre du compteur 3 ---')
for k in ('REF', 'J03'):
    im, px = ims[k]
    b = BOX[k]
    bg = FOND[k]
    cx = (b['fen3'][0] + b['fen3'][1]) // 2
    print('  [%s] x=%d (centre du compteur 3), levée (R,G,B) par rapport à %s :' % (k, cx, bg))
    s = []
    for y in range(b['yfen'][0] + 2, b['ylib'][0] - 2, 3):
        c = px[cx, y]
        s.append('%d:%+d/%+d/%+d' % (y - b['ych'][0], c[0] - bg[0], c[1] - bg[1], c[2] - bg[2]))
    print('      ' + '  '.join(s))

print('\n--- C. étendue du halo du compteur 3 (seuils décroissants) ---')
for k in ('REF', 'J03'):
    im, px = ims[k]
    b = BOX[k]; bg = FOND[k]
    x0, x1 = b['fen3'][0] + 8, b['fen3'][1] - 8
    y0, y1 = b['yfen'][0] + 4, b['ylib'][0] - 4
    for s, nom in ((90, 'cœur du chiffre'), (28, 'halo moyen'), (12, 'halo faible')):
        e = ink_extent(px, x0, x1, y0, y1, bg, s)
        print('    [%s] seuil>%2d/255  %-16s  y=%s  h=%s' % (k, s, nom, (e[0], e[1]) if e else None, e[2] if e else None))

print('\nCONTRÔLE NÉGATIF — profil hors .fen (entre compteur 1 et 2) :')
for k in ('REF', 'J03'):
    im, px = ims[k]
    b = BOX[k]
    y = (b['yfen'][0] + b['yfen'][1]) // 2
    vals = [px[x, y] for x in range(b['fen1'][1] + 6, b['fen1'][1] + 24)]
    lum = lambda c: 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]
    d = lum(max(vals, key=lum)) - lum(min(vals, key=lum))
    print('   [%s] y=%d  amplitude=%.1f  => %s' % (k, y, d, 'PLAT' if d < 12 else 'NON PLAT'))
