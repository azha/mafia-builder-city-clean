#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""01 — Repères : trouver le cerne d'or (.cerne, #b08d3e) du panneau hrz6
dans la référence et dans chaque capture, poser l'offset et l'échelle.

Méthode : les deux MONTANTS verticaux du cerne sont les seules colonnes qui
portent une longue course d'or. On les cherche d'abord (colonnes), puis on
suit le montant gauche pour trouver le haut et le bas du cerne.
Le trait d'or du bandeau HUD (horizontal, pleine largeur) est ainsi évité.

Contrôle POSITIF : largeur intérieure du cerne — même 1080 px, même ×3,6
(dossier.md) => ratio attendu 1,00 à ±2 px.
Contrôle NÉGATIF : la hauteur du cerne DOIT différer entre 1920 et 2400.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
REF = os.path.join(R, 'reference-1080x2102.png')
CAPDIR = os.path.join(R, 'captures')
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
CAPS = [os.path.join(CAPDIR, 'J03_HorizonPied' + STEM + s + '.png') for s in ('1080x2400', '1080x1920')] \
     + [os.path.join(CAPDIR, 'J05_HorizonVide' + STEM + s + '.png') for s in ('1080x2400', '1080x1920')]

GOLD = (0xb0, 0x8d, 0x3e)


def is_gold(p, tol=52):
    return (abs(p[0] - GOLD[0]) < tol and abs(p[1] - GOLD[1]) < tol and abs(p[2] - GOLD[2]) < tol)


def cerne(path):
    im = Image.open(path).convert('RGB')
    print('  OUVERT %-26s %s' % (os.path.basename(path)[:26], im.size))
    w, h = im.size
    px = im.load()
    # 1) colonnes : longue course verticale d'or
    best = []
    for x in range(w):
        run = 0
        mx = 0
        for y in range(h):
            if is_gold(px[x, y]):
                run += 1
                mx = max(mx, run)
            else:
                run = 0
        best.append(mx)
    seuil = 0.25 * h
    cands = [x for x in range(w) if best[x] > seuil]
    xg, xd = min(cands), max(cands)
    # 2) le long du montant gauche : haut et bas de la course la plus longue
    ys = [y for y in range(h) if is_gold(px[xg, y])]
    # plus longue course contiguë (tolérance de 3 px de trou)
    runs, cur = [], [ys[0], ys[0]]
    for y in ys[1:]:
        if y - cur[1] <= 4:
            cur[1] = y
        else:
            runs.append(tuple(cur)); cur = [y, y]
    runs.append(tuple(cur))
    y0, y1 = max(runs, key=lambda r: r[1] - r[0])
    return im, (xg, y0, xd, y1)


print('=' * 72)
print("01 — REPÈRES  (cerne d'or #b08d3e du panneau hrz6)")
print('=' * 72)
res = {}
for p in [REF] + CAPS:
    im, bb = cerne(p)
    res[os.path.basename(p)[:26]] = bb
    print('    cerne = (%d, %d, %d, %d)   L=%d px   H=%d px'
          % (bb[0], bb[1], bb[2], bb[3], bb[2] - bb[0] + 1, bb[3] - bb[1] + 1))

ref = res['reference-1080x2102.png'[:26]]
wref = ref[2] - ref[0] + 1
href = ref[3] - ref[1] + 1
print()
print('CONTRÔLE POSITIF — largeur du cerne (échelle attendue 1,00) :')
for k, bb in res.items():
    L = bb[2] - bb[0] + 1
    print('  %-26s L=%4d   ratio=%.4f   delta=%+d px' % (k, L, L / wref, L - wref))
print()
print('CONTRÔLE NÉGATIF — hauteur du cerne (DOIT différer 1920 vs 2400) :')
for k, bb in res.items():
    H = bb[3] - bb[1] + 1
    print('  %-26s H=%4d   delta/réf=%+d px' % (k, H, H - href))
print()
print('REPÈRE à citer : origine = (x0, y0) du cerne ; unité = px (échelle 1,00).')
for k, bb in res.items():
    print('  %-26s origine=(%d, %d)  bas=%d' % (k, bb[0], bb[1], bb[3]))
