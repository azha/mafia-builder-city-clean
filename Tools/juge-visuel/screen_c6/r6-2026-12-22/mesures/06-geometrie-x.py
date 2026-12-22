#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""06 — Géométrie horizontale : colonnes de bord (#2a3648) à une hauteur donnée,
pour situer .elast, .ct, .fen, .pann et le CTA. On mesure l'ENCRE du trait.

Contrôle POSITIF : le cerne d'or (script 01) doit être retrouvé aux mêmes x
(21/1058 réf, 18/1061 capture) — écart de 3 px déjà connu et admis.
Contrôle NÉGATIF : une hauteur prise dans un aplat ne doit donner AUCUN bord.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = {
    'REF': os.path.join(R, 'reference-1080x2102.png'),
    'J03': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'),
    'J05': os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'),
}
BORD = (0x2a, 0x36, 0x48)
GOLD = (0xb0, 0x8d, 0x3e)

COUPES = [
    ('REF', 'au travers de la carte 1', 1000),
    ('J03', 'au travers de la carte 1', 1000),
    ('REF', 'au travers de .elast (vide entre cartes)', 1071),
    ('J03', 'au travers de .elast (vide)', 1400),
    ('REF', 'au travers du compteur 2', 720),
    ('J03', 'au travers du compteur 2', 790),
    ('REF', 'au travers du CTA', 1950),
    ('J03', 'au travers du CTA', 1963),
    ('J03', 'au travers du panneau pourquoi', 1800),
    ('J05', 'au travers du panneau pourquoi', 1990),
    ('J05', 'au travers de .elast (vide)', 1100),
]


def cols(px, y, w, cible, tol):
    out = []
    for x in range(w):
        if max(abs(px[x, y][i] - cible[i]) for i in range(3)) <= tol:
            out.append(x)
    g = []
    for x in out:
        if g and x - g[-1][-1] <= 2:
            g[-1].append(x)
        else:
            g.append([x])
    return [(a[0], a[-1]) for a in g]


print('=' * 92)
print('06 — GÉOMÉTRIE HORIZONTALE (colonnes de bord #2a3648 et d\'or #b08d3e)')
print('=' * 92)
ims = {}
for k, p in P.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-5s %-34s %s' % (k, os.path.basename(p)[:34], im.size))
    ims[k] = (im, im.load(), im.size[0])
print()
for k, lib, y in COUPES:
    im, px, w = ims[k]
    b = cols(px, y, w, BORD, 26)
    o = cols(px, y, w, GOLD, 52)
    print('  [%s] y=%4d  %-42s' % (k, y, lib))
    print('        bords #2a3648 : %s' % (b if b else 'aucun'))
    print('        or    #b08d3e : %s' % (o if o else 'aucun'))
print()
print('CONTRÔLE NÉGATIF — coupe dans un aplat pur (milieu du vide de .elast, J03 y=1400) :')
im, px, w = ims['J03']
print('        bords trouvés hors cerne/elast :',
      [t for t in cols(px, 1400, w, BORD, 26)])
