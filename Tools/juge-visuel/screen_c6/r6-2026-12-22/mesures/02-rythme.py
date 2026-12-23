#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""02 — Rythme vertical et frontières : profil de la MÉDIANE RGB par ligne
à l'intérieur du panneau, et détection des lignes de bord (#2a3648).

Repère : origine = coin haut-gauche du cerne (script 01).
Contrôle POSITIF : la couleur du trait de bord trouvé doit tomber sur le token
CSS #2a3648 (.hrz6 .fen/.elast/.ct/.pann { border:1px solid #2a3648 }).
Contrôle NÉGATIF : une ligne prise au milieu d'un aplat ne doit PAS être
classée « bord ».
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
FILES = {
    'REF   #113': (os.path.join(R, 'reference-1080x2102.png'), (21, 460, 1058, 2069)),
    'J03 2400  ': (os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'), (18, 529, 1061, 2208)),
    'J03 1920  ': (os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x1920.png'), (18, 429, 1061, 1728)),
    'J05 2400  ': (os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'), (18, 529, 1061, 2208)),
    'J05 1920  ': (os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x1920.png'), (18, 429, 1061, 1728)),
}
BORD = (0x2a, 0x36, 0x48)


def med(vals):
    v = sorted(vals)
    return v[len(v) // 2]


def profil(path, bb):
    im = Image.open(path).convert('RGB')
    print('OUVERT %-20s %s   cerne=%s' % (os.path.basename(path)[:20], im.size, bb))
    px = im.load()
    x0, y0, x1, y1 = bb
    xa, xb = x0 + 30, x1 - 30
    out = []
    for y in range(y0, y1 + 1):
        rs = [px[x, y][0] for x in range(xa, xb, 3)]
        gs = [px[x, y][1] for x in range(xa, xb, 3)]
        bs = [px[x, y][2] for x in range(xa, xb, 3)]
        out.append((med(rs), med(gs), med(bs)))
    return im, out


def dist(a, b):
    return max(abs(a[0] - b[0]), abs(a[1] - b[1]), abs(a[2] - b[2]))


print('=' * 78)
print('02 — RYTHME VERTICAL : frontières (médiane de ligne proche de #2a3648)')
print('=' * 78)
for name, (p, bb) in FILES.items():
    im, prof = profil(p, bb)
    y0 = bb[1]
    H = len(prof)
    bords = [i for i, c in enumerate(prof) if dist(c, BORD) <= 26]
    # regrouper
    groups = []
    for i in bords:
        if groups and i - groups[-1][-1] <= 2:
            groups[-1].append(i)
        else:
            groups.append([i])
    print('  %s  H_panneau=%d px' % (name, H))
    for g in groups:
        a, b = g[0], g[-1]
        c = prof[(a + b) // 2]
        print('     bord  y=%4d..%4d (abs %4d..%4d)  %5.1f%% du panneau   RGB=%s'
              % (a, b, a + y0, b + y0, 100.0 * a / H, c))
    print()

print('CONTRÔLE POSITIF — token CSS du bord : #2a3648 = (42, 54, 72)')
print('CONTRÔLE NÉGATIF — aplats attendus NON classés bord :')
for name, (p, bb) in FILES.items():
    im, prof = profil(p, bb)
    H = len(prof)
    for frac in (0.55, 0.62):
        i = int(H * frac)
        print('   %s  y=%4d  RGB=%s  ecart_au_bord=%d  => %s'
              % (name, i, prof[i], dist(prof[i], BORD),
                 'BORD' if dist(prof[i], BORD) <= 26 else 'aplat (ok)'))
