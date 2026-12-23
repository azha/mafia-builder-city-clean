#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""03 — Couleurs d'aplat : médiane d'une fenêtre, ≥ 3 px de tout bord.
Chaque aplat est confronté au TOKEN de la CSS de la maquette (css-hrz6.css).

Contrôle POSITIF : le bord #2a3648 et le fond de carte #111823 doivent tomber
sur le token à ≤ 6/255 par canal dans la RÉFÉRENCE (si non, l'instrument ment).
Contrôle NÉGATIF : le fond de carte (#111823) et le fond de liste (#0d0f10)
doivent être DISTINGUÉS par l'instrument (ils diffèrent de 8/255 sur B).
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P_REF = os.path.join(R, 'reference-1080x2102.png')
P_J03 = os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png')
P_J05 = os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png')

TOK = {
    'bord #2a3648':        (0x2a, 0x36, 0x48),
    'carte .ct #111823':   (0x11, 0x18, 0x23),
    'liste .elast #0d0f10': (0x0d, 0x0f, 0x10),
    'fenêtre .fen #0a0e16': (0x0a, 0x0e, 0x16),
    'panneau .pann #111823': (0x11, 0x18, 0x23),
    'cta .cta6 #16191b':   (0x16, 0x19, 0x1b),
    'or du cerne #b08d3e': (0xb0, 0x8d, 0x3e),
    'titre #f2c96b':       (0xf2, 0xc9, 0x6b),
    'cyan compteur #7fd4d9': (0x7f, 0xd4, 0xd9),
}


def medwin(im, cx, cy, rw=14, rh=5):
    px = im.load()
    rs, gs, bs = [], [], []
    for y in range(cy - rh, cy + rh + 1):
        for x in range(cx - rw, cx + rw + 1):
            p = px[x, y]
            rs.append(p[0]); gs.append(p[1]); bs.append(p[2])
    rs.sort(); gs.sort(); bs.sort()
    n = len(rs) // 2
    return (rs[n], gs[n], bs[n])


def show(label, im, cx, cy, tok, rw=14, rh=5):
    c = medwin(im, cx, cy, rw, rh)
    t = TOK[tok]
    d = (c[0] - t[0], c[1] - t[1], c[2] - t[2])
    worst = max(abs(v) for v in d)
    print('  %-34s (%4d,%4d)  mesuré=%-16s token %-22s delta=(%+d,%+d,%+d)  max=%d  %s'
          % (label, cx, cy, str(c), tok, d[0], d[1], d[2], worst,
             'ÉGAL' if worst <= 6 else 'ÉCART'))
    return c


print('=' * 100)
print('03 — COULEURS D\'APLAT (médiane de fenêtre 29x11, ≥3 px de tout bord)')
print('=' * 100)
ref = Image.open(P_REF).convert('RGB'); print('OUVERT reference', ref.size)
j03 = Image.open(P_J03).convert('RGB'); print('OUVERT J03 2400 ', j03.size)
j05 = Image.open(P_J05).convert('RGB'); print('OUVERT J05 2400 ', j05.size)

print('\n-- RÉFÉRENCE #113 (repère cerne = 21,460) --')
show('fond de carte .ct (ct1)',      ref, 540, 1000, 'carte .ct #111823')
show('fond de liste .elast (entre-deux)', ref, 540, 1071, 'liste .elast #0d0f10', rw=14, rh=3)
show('fond fenêtre .fen (compteur 2)', ref, 480, 700, 'fenêtre .fen #0a0e16')
show('fond du CTA .cta6',            ref, 300, 1945, 'cta .cta6 #16191b')

print('\n-- J03 1080x2400 (repère cerne = 18,529) --')
show('fond de carte .ct (carte 1)',  j03, 820, 1000, 'carte .ct #111823')
show('fond de liste .elast (vide)',  j03, 540, 1400, 'liste .elast #0d0f10')
show('fond de liste .elast (haut)',  j03, 540, 1120, 'liste .elast #0d0f10')
show('fond fenêtre .fen (compteur 2)', j03, 480, 770, 'fenêtre .fen #0a0e16')
show('fond du panneau .pann',        j03, 900, 1760, 'panneau .pann #111823')
show('fond du CTA .cta6',            j03, 250, 1963, 'cta .cta6 #16191b')

print('\n-- J05 1080x2400 --')
show('fond de liste .elast (vide)',  j05, 540, 1100, 'liste .elast #0d0f10')
show('fond du panneau .pann',        j05, 900, 1980, 'panneau .pann #111823')

print('\nCONTRÔLE NÉGATIF — l\'instrument sépare-t-il #111823 de #0d0f10 ?')
a = medwin(ref, 540, 1000); b = medwin(ref, 540, 1071, 14, 3)
print('   .ct=%s   .elast=%s   ecart max par canal=%d  => %s'
      % (a, b, max(abs(a[i] - b[i]) for i in range(3)),
         'DISCRIMINE' if max(abs(a[i] - b[i]) for i in range(3)) > 6 else 'NE DISCRIMINE PAS'))
