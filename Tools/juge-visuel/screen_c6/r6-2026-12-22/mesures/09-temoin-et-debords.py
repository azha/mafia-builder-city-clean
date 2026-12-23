#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""09 — (A) BON TÉMOIN : l'étiquette « VU » de la capture se compare à la
carte 2 de la référence (« La séquence nommée », état `vu`), PAS à la carte 1
(« neuf », #ffd23f). (B) Retraits de la condition. (C) Débords : rien ne doit
sortir du cerne ni être coupé, aux deux résolutions.

Contrôle POSITIF : l'étiquette « neuf » de la carte 1 de la référence doit
sortir à #ffd23f (couleur inline du cadre #113) — si l'instrument rend #8a979c
sur cette carte, il lit la mauvaise carte.
Contrôle NÉGATIF : les deux étiquettes de la référence (« neuf » / « vu »)
doivent être SÉPARÉES par l'instrument.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = {
    'REF': os.path.join(R, 'reference-1080x2102.png'),
    'J03_24': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'),
    'J03_19': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x1920.png'),
    'J05_24': os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'),
    'J05_19': os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x1920.png'),
}
CERNE = {'REF': (21, 460, 1058, 2069), 'J03_24': (18, 529, 1061, 2208),
         'J03_19': (18, 429, 1061, 1728), 'J05_24': (18, 529, 1061, 2208),
         'J05_19': (18, 429, 1061, 1728)}
HEX = lambda c: '#%02x%02x%02x' % c


def coeur(px, box, pct=0.90):
    x0, y0, x1, y1 = box
    pts = [px[x, y] for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)]
    pts.sort(key=lambda p: 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2])
    top = pts[int(len(pts) * pct):] or pts[-1:]
    n = len(top) // 2
    return (sorted(p[0] for p in top)[n], sorted(p[1] for p in top)[n], sorted(p[2] for p in top)[n])


def bbox_encre(px, box, bg, seuil=50):
    x0, y0, x1, y1 = box
    pts = [(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)
           if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > seuil]
    if not pts:
        return None
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return (min(xs), min(ys), max(xs), max(ys))


print('=' * 100)
print('09 — TÉMOIN, RETRAITS, DÉBORDS')
print('=' * 100)
ims = {}
for k, p in P.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-7s %-36s %s' % (k, os.path.basename(p)[:36], im.size))
    ims[k] = (im, im.load())

print('\n--- A. étiquette de carte : choisir le BON témoin ---')
CAS = [('REF', 'carte 1 « NEUF » (MAUVAIS témoin)', (900, 872, 975, 902), (17, 24, 35)),
       ('REF', 'carte 2 « VU »   (BON témoin)',    (900, 1096, 975, 1126), (17, 24, 35)),
       ('J03_24', 'carte 1 « VU »',                (925, 941, 1000, 975), (13, 22, 34))]
vals = {}
for k, lib, box, bg in CAS:
    im, px = ims[k]
    c = coeur(px, box)
    bb = bbox_encre(px, box, bg)
    vals[lib] = c
    print('   [%-6s] %-34s encre=%s   bbox=%s   h=%s  l=%s'
          % (k, lib, HEX(c), bb, bb[3] - bb[1] + 1 if bb else None, bb[2] - bb[0] + 1 if bb else None))
a = vals['carte 1 « NEUF » (MAUVAIS témoin)']; b = vals['carte 2 « VU »   (BON témoin)']
print('   CONTRÔLE POSITIF : « neuf » doit être #ffd23f -> %s  %s' % (HEX(a), 'OK' if HEX(a) == '#ffd23f' else 'KO'))
print('   CONTRÔLE NÉGATIF : les deux étiquettes séparées ? ecart=%d -> %s'
      % (max(abs(a[i] - b[i]) for i in range(3)),
         'DISCRIMINE' if max(abs(a[i] - b[i]) for i in range(3)) > 6 else 'NON'))

print('\n--- B. retrait de la condition (puce et texte), mesuré depuis le BORD GAUCHE de la carte ---')
# bord gauche de .ct relevé au script 06 : REF x=82..84 ; J03 x=75..78
RET = [('REF', 82, 'puce', 126), ('REF', 82, 'texte de condition', 151),
       ('REF', 82, 'titre de carte', 118), ('REF', 82, 'clé technique', 126),
       ('J03_24', 75, 'puce', 110), ('J03_24', 75, 'texte de condition', 129),
       ('J03_24', 75, 'titre de carte', 109), ('J03_24', 75, 'description servie', 108)]
for k, bord, lib, x in RET:
    print('   [%-6s] %-22s x=%4d  retrait = %3d px  (%.2f %% de la largeur du panneau)'
          % (k, lib, x, x - bord, 100.0 * (x - bord) / 1040))

print('\n--- C. DÉBORDS : encre la plus proche du cerne, et encre HORS cerne ---')
for k in ('J03_24', 'J03_19', 'J05_24', 'J05_19'):
    im, px = ims[k]
    x0, y0, x1, y1 = CERNE[k]
    w, h = im.size
    # encre = pixel clair (lum > 70) dans la bande intérieure du panneau
    lum = lambda c: 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]
    marge_g = min((x for y in range(y0 + 8, y1 - 8, 3) for x in range(x0 + 2, x0 + 60)
                   if lum(px[x, y]) > 70), default=None)
    marge_d = max((x for y in range(y0 + 8, y1 - 8, 3) for x in range(x1 - 60, x1 - 2)
                   if lum(px[x, y]) > 70), default=None)
    dehors = [(x, y) for y in range(y1 + 3, min(y1 + 40, h), 2) for x in range(x0 + 10, x1 - 10, 6)
              if lum(px[x, y]) > 70]
    print('   [%-6s] cerne x=%d..%d  encre la plus à gauche=%s (marge %s px) ; '
          'la plus à droite=%s (marge %s px) ; encre sous le cerne (40 px) : %d px'
          % (k, x0, x1, marge_g, (marge_g - x0) if marge_g else None,
             marge_d, (x1 - marge_d) if marge_d else None, len(dehors)))

print('\n--- D. panneau « pourquoi » : nombre de lignes (surtitre présent ?) ---')
for k, box, bg in (('J03_24', (85, 1700, 1000, 1880), (13, 22, 34)),
                   ('J05_24', (85, 1830, 1000, 2090), (13, 22, 34))):
    im, px = ims[k]
    x0, y0, x1, y1 = box
    ys = [y for y in range(y0, y1) if sum(1 for x in range(x0, x1, 2)
          if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > 45) >= 3]
    g = []
    for y in ys:
        if g and y - g[-1][-1] <= 5:
            g[-1].append(y)
        else:
            g.append([y])
    print('   [%-6s] %d ligne(s) : %s' % (k, len(g), [(a[0], a[-1]) for a in g]))
