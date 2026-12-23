#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""04 — Lignes de texte : à l'INTÉRIEUR de chaque zone (bords exclus), découper
en lignes d'encre et donner la bbox de l'ENCRE (jamais une boîte supposée).

Encre = pixel dont un canal s'écarte de > 34/255 de la médiane de sa ligne.
Repère : les zones sont données en coordonnées ABSOLUES de l'image ; le cerne
du script 01 est rappelé pour chaque image.

Contrôle POSITIF : la ligne « L'horizon » existe dans les deux images et sa
hauteur d'encre doit être la même (même chaîne, même échelle 1,00).
Contrôle NÉGATIF : une zone prise dans le vide de .elast ne rend AUCUNE ligne.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
PATH = {
    'REF': os.path.join(R, 'reference-1080x2102.png'),
    'J03_2400': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'),
    'J03_1920': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x1920.png'),
    'J05_2400': os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'),
    'J05_1920': os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x1920.png'),
}
CERNE = {'REF': (21, 460), 'J03_2400': (18, 529), 'J03_1920': (18, 429),
         'J05_2400': (18, 529), 'J05_1920': (18, 429)}

# zones intérieures (bords exclus de 4 px), coordonnées absolues
ZONES = {
    'REF': [
        ('enseigne',        (40, 487, 1040, 640)),
        ('compteur 1',      (55, 684, 355, 788)),
        ('compteur 2',      (390, 684, 690, 788)),
        ('compteur 3',      (722, 684, 1022, 788)),
        ('carte 1 (neuf)',  (90, 859, 990, 1056)),
        ('carte 2 (vu)',    (90, 1083, 990, 1281)),
        ('CTA',             (60, 1905, 1020, 1992)),
        ('note du pied',    (60, 2012, 1020, 2045)),
    ],
    'J03_2400': [
        ('enseigne',        (40, 557, 1040, 710)),
        ('compteur 1',      (55, 754, 355, 858)),
        ('compteur 2',      (390, 754, 690, 858)),
        ('compteur 3',      (722, 754, 1022, 858)),
        ('carte 1 (vu)',    (90, 929, 990, 1078)),
        ('VIDE de .elast',  (90, 1150, 990, 1600)),
        ('panneau pourquoi', (60, 1699, 1020, 1880)),
        ('CTA',             (60, 1925, 1020, 2000)),
        ('second geste',    (60, 2040, 1020, 2085)),
    ],
    'J05_2400': [
        ('enseigne',        (40, 557, 1040, 710)),
        ('compteur 1',      (55, 754, 355, 858)),
        ('etat vide .rien', (90, 900, 990, 1780)),
        ('panneau pourquoi', (60, 1792, 1020, 2095)),
    ],
    'J03_1920': [
        ('enseigne',        (40, 457, 1040, 610)),
        ('carte 1 (vu)',    (90, 829, 990, 978)),
        ('VIDE de .elast',  (90, 1000, 990, 1170)),
        ('CTA',             (60, 1445, 1020, 1520)),
        ('second geste',    (60, 1560, 1020, 1605)),
    ],
    'J05_1920': [
        ('enseigne',        (40, 457, 1040, 610)),
        ('etat vide .rien', (90, 800, 990, 1300)),
        ('panneau pourquoi', (60, 1312, 1020, 1615)),
    ],
}


def med(v):
    s = sorted(v); return s[len(s) // 2]


def lignes_zone(px, z, seuil=34, minink=5):
    x0, y0, x1, y1 = z
    rows = []
    for y in range(y0, y1 + 1):
        vals = [px[x, y] for x in range(x0, x1 + 1)]
        mr = med([v[0] for v in vals]); mg = med([v[1] for v in vals]); mb = med([v[2] for v in vals])
        rows.append([x for x, v in zip(range(x0, x1 + 1), vals)
                     if max(abs(v[0] - mr), abs(v[1] - mg), abs(v[2] - mb)) > seuil])
    groups, cur = [], None
    for i, ink in enumerate(rows):
        if len(ink) >= minink:
            cur = [i, i] if cur is None else [cur[0], i]
        elif cur is not None and i - cur[1] > 3:
            groups.append(cur); cur = None
    if cur:
        groups.append(cur)
    out = []
    for a, b in groups:
        xs = [x for i in range(a, b + 1) for x in rows[i]]
        out.append((a + y0, b + y0, min(xs), max(xs), b - a + 1))
    return out


if __name__ == '__main__':
    print('=' * 96)
    print("04 — LIGNES D'ENCRE par zone")
    print('=' * 96)
    for k in ('REF', 'J03_2400', 'J05_2400', 'J03_1920', 'J05_1920'):
        im = Image.open(PATH[k]).convert('RGB')
        print('OUVERT %-26s %s   cerne=%s' % (os.path.basename(PATH[k])[:26], im.size, CERNE[k]))
        px = im.load()
        cy = CERNE[k][1]
        for nom, z in ZONES[k]:
            L = lignes_zone(px, z)
            print('  [%s] %-18s zone=%s -> %d ligne(s)' % (k, nom, z, len(L)))
            for (a, b, xa, xb, h) in L:
                print('        y=%4d..%4d  h_encre=%3d  x=%4d..%4d  larg=%4d  y_rel=%4d'
                      % (a, b, h, xa, xb, xb - xa + 1, a - cy))
        print()
