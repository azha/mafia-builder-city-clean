#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m8 — les écarts du bandeau sont-ils PROPRES à ㊵ ou partagés par toutes les planches ?

Un écart de chrome partagé se compte à part : il n'appartient pas à l'écran jugé. Critère :
la même grandeur, mesurée sur d'autres planches du même tirage, doit sortir IDENTIQUE.

Contrôle positif : la bbox de « ARGENT » (même mot sur toutes les planches) doit être la
même partout si le bandeau est bien un composant partagé.
Contrôle négatif : le cadre or du panneau, lui, n'existe QUE sur ㊵ — l'instrument doit le
voir sur E10 et pas sur E02/E05/E07, sinon il ne distingue pas les écrans.
"""
from PIL import Image

P = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/'
FICHIERS = ['E10_Filire_1080x2400.png', 'E05_Loi_1080x2400.png',
            'E02_Carnet_1080x2400.png', 'E07_Boutique_1080x2400.png']


def est_or(p):
    r, g, b = p
    return r > 140 and g > 100 and b < 120 and r - b > 50


def lum(p):
    return sum(p) / 3


def bbox(px, x0, y0, x1, y1, s=60):
    e = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if lum(px[x, y]) > s]
    return (min(p[0] for p in e), max(p[0] for p in e),
            min(p[1] for p in e), max(p[1] for p in e), len(e)) if e else None


for f in FICHIERS:
    im = Image.open(P + f).convert('RGB')
    px = im.load()
    print(f'== {f}  taille={im.size[0]}x{im.size[1]}')
    filet = [y for y in range(100, 200) if sum(1 for x in range(0, 1080, 2) if est_or(px[x, y])) > 150]
    xs = [x for x in range(350, 730) if est_or(px[x, 110])]
    print(f'   filet or sous le bandeau : {filet}   médaillon (y=110) Ø {max(xs)-min(xs)+1} px')
    print(f'   « ARGENT »  bbox+compte : {bbox(px, 30, 20, 220, 52)}')
    print(f'   crochet gris à gauche de la somme : {bbox(px, 0, 55, 42, 80)}')
    print(f'   « JOUR … »  bbox+compte : {bbox(px, 900, 20, 1060, 55)}')
    cadre = [x for x in range(10, 40) if sum(1 for y in range(600, 1600, 4) if est_or(px[x, y])) > 200]
    print(f'   cadre or du panneau (contrôle négatif, colonnes) : {cadre if cadre else "AUCUN"}')
