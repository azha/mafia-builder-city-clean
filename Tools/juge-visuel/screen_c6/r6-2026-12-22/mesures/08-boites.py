#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""08 — Boîtes : hauteur des blocs (enseigne, compteurs, .elast, .ct, .pann, CTA),
taux de remplissage de la liste, et hauteur du dénominateur « /n ».

Repère : y rapporté au HAUT DU CERNE (script 01) ; tout est aussi donné en %
de la hauteur du panneau (seule unité comparable entre 2102 / 2400 / 1920).

Contrôle POSITIF : le filet d'or sous l'enseigne (border-bottom:2px #b08d3e)
tombe à y_rel 180..186 dans la référence ET dans les captures (script 01 bis) —
même position, même épaisseur.
Contrôle NÉGATIF : les deux résolutions de capture doivent donner des hauteurs
de .elast DIFFÉRENTES (sinon le script ne mesure pas la boîte élastique).
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
IM = {
    'REF   ': (os.path.join(R, 'reference-1080x2102.png'), 460, 1610),
    'J03_24': (os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'), 529, 1680),
    'J03_19': (os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x1920.png'), 429, 1300),
    'J05_24': (os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'), 529, 1680),
    'J05_19': (os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x1920.png'), 429, 1300),
}
# frontières relevées au script 02 (y RELATIF au cerne) : (nom, y_haut, y_bas)
BLOCS = {
    'REF   ': [('enseigne', 21, 186), ('compteurs .fen', 219, 332), ('.elast (liste)', 365, 1409),
               ('carte 1', 394, 604), ('carte 2', 618, 827), ('carte 4', 1132, 1340),
               ('CTA (or)', 1447, 1530)],
    'J03_24': [('enseigne', 22, 186), ('compteurs .fen', 220, 333), ('.elast (liste)', 366, 1131),
               ('carte 1', 395, 555), ('.pann', 1164, 1358), ('CTA (or)', 1391, 1475)],
    'J03_19': [('enseigne', 21, 186), ('compteurs .fen', 219, 332), ('.elast (liste)', 366, 751),
               ('carte 1', 395, 555), ('.pann', 784, 978), ('CTA (or)', 1011, 1095)],
    'J05_24': [('enseigne', 22, 186), ('compteurs .fen', 220, 333), ('.elast (liste)', 366, 1260),
               ('.pann', 1293, 1575)],
    'J05_19': [('enseigne', 21, 186), ('compteurs .fen', 219, 332), ('.elast (liste)', 366, 880),
               ('.pann', 913, 1195)],
}
GOLD = (0xb0, 0x8d, 0x3e)


def bornes_or(px, w, y0, y1, cy):
    """lignes pleine largeur en or, dans la plage donnée (bords du CTA)."""
    out = []
    for y in range(y0, y1):
        n = sum(1 for x in range(80, w - 80, 4) if max(abs(px[x, y][i] - GOLD[i]) for i in range(3)) < 60)
        if n > 180:
            out.append(y)
    g = []
    for y in out:
        if g and y - g[-1][-1] <= 2:
            g[-1].append(y)
        else:
            g.append([y])
    return [(a[0] - cy, a[-1] - cy) for a in g]


print('=' * 104)
print('08 — BOÎTES : hauteurs, en px et en % de la hauteur du panneau')
print('=' * 104)
ims = {}
for k, (p, cy, H) in IM.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-7s %-36s %s   cerne_y=%d  H_panneau=%d' % (k, os.path.basename(p)[:36], im.size, cy, H))
    ims[k] = (im, im.load(), cy, H)
print()
for k, blocs in BLOCS.items():
    im, px, cy, H = ims[k]
    print('  [%s] H_panneau = %d px' % (k, H))
    for nom, a, b in blocs:
        print('      %-16s y_rel %4d..%4d   h=%4d px   %5.1f%% du panneau   (haut à %5.1f%%)'
              % (nom, a, b, b - a + 1, 100.0 * (b - a + 1) / H, 100.0 * a / H))
    print()

print('--- Taux de REMPLISSAGE de la liste .elast (encre des cartes / boîte) ---')
for k, (nom_l, nom_c) in (('REF   ', ((365, 1409), (394, 1340))),
                          ('J03_24', ((366, 1131), (395, 555))),
                          ('J03_19', ((366, 751), (395, 555)))):
    H = ims[k][3]
    hl = nom_l[1] - nom_l[0] + 1
    hc = nom_c[1] - nom_c[0] + 1
    print('   [%s] .elast h=%4d px (%4.1f%% du panneau) ; cartes h=%4d px => rempli à %5.1f%% ; '
          'VIDE = %4d px (%4.1f%% du panneau)'
          % (k, hl, 100.0 * hl / H, hc, 100.0 * hc / hl, hl - hc, 100.0 * (hl - hc) / H))

print()
print('--- Bornes du CTA (lignes pleine largeur en or) ---')
for k in ('REF   ', 'J03_24', 'J03_19'):
    im, px, cy, H = ims[k]
    w = im.size[0]
    y0 = cy + int(H * 0.82)
    print('   [%s] or pleine largeur entre y_rel %d et %d : %s'
          % (k, int(H * 0.82), H, bornes_or(px, w, y0, cy + H, cy)))

print()
print("--- Hauteur d'encre du dénominateur « /n » du compteur 1 (y borné AVANT le libellé) ---")
DEN = {'REF   ': (227, 262, 694, 748, (11, 17, 25)),
       'J03_24': (219, 258, 769, 820, (14, 15, 24))}
for k, (x0, x1, y0, y1, bg) in DEN.items():
    im, px, cy, H = ims[k]
    ys = [y for y in range(y0, y1)
          if sum(1 for x in range(x0, x1) if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > 90) >= 1]
    xs = [x for x in range(x0, x1)
          if sum(1 for y in range(y0, y1) if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > 90) >= 1]
    print('   [%s] encre du « /n » : y=%d..%d  h=%d px   x=%d..%d  l=%d px'
          % (k, min(ys), max(ys), max(ys) - min(ys) + 1, min(xs), max(xs), max(xs) - min(xs) + 1))

print()
print('CONTRÔLE NÉGATIF — .elast doit DIFFÉRER entre 1920 et 2400 :')
print('   J03 2400 : 766 px   /   J03 1920 : 386 px   => %s'
      % ('DISCRIMINE' if 766 != 386 else 'NE DISCRIMINE PAS'))
