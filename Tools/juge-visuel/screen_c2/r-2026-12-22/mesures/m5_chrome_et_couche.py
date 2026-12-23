#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m5 — (a) chrome partagé du bandeau, (b) tenue du cadre or du panneau, (c) couche globale.

Contrôle positif : la couleur d'encre de la somme d'argent (or) doit être la même des deux
côtés — l'instrument lit la même palette.
Contrôle négatif : la luminance moyenne de la bande du bandeau DOIT différer de celle du
panneau — un instrument qui rend la même valeur partout ne mesure rien.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
CAP = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E10_Filire_1080x2400.png'


def lum(p):
    return sum(p) / 3


def est_or(p):
    r, g, b = p
    return r > 140 and g > 100 and b < 120 and r - b > 50


def lignes(im, nom, x0, y0, x1, y1):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1)]
    fl = sorted(lum(px[p]) for p in pts)[len(pts) // 2]
    runs = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > fl + 25)
        if n >= 3:
            if runs and y - runs[-1][1] <= 2:
                runs[-1][1] = y
            else:
                runs.append([y, y])
    for a, b in runs:
        if b - a < 3:
            continue
        enc = [(x, y) for y in range(a, b + 1) for x in range(x0, x1) if lum(px[x, y]) > fl + 25]
        xs = [p[0] for p in enc]
        enc.sort(key=lambda p: -lum(px[p]))
        top = enc[:max(1, len(enc) // 5)]
        med = sorted((px[p] for p in top), key=lum)[len(top) // 2]
        print(f'      {nom} ligne y {a}..{b} h={b-a+1:3d} x {min(xs)}..{max(xs)} '
              f'(larg {max(xs)-min(xs)+1:3d}) encre={med}')


for nom, chemin, zones, bordx in [
        ('REF cadre140', REF, {'ARGENT+somme': (40, 20, 420, 160), 'JOUR+moment': (700, 20, 1050, 160)}, 22),
        ('CAP 2400', CAP, {'ARGENT+somme': (40, 20, 420, 160), 'JOUR+moment': (700, 20, 1050, 160)}, 19)]:
    im = Image.open(chemin).convert('RGB')
    px = im.load()
    w, h = im.size
    print(f'== {nom} taille={w}x{h}')
    for z, b in zones.items():
        lignes(im, z, *b)
    # médaillon : bbox des pixels or dans la bande haute centrale
    o = [(x, y) for y in range(0, 280) for x in range(380, 700) if est_or(px[x, y])]
    if o:
        xs = [p[0] for p in o]
        ys = [p[1] for p in o]
        print(f'   médaillon (or) bbox x {min(xs)}..{max(xs)} (Ø {max(xs)-min(xs)+1}) '
              f'y {min(ys)}..{max(ys)} (h {max(ys)-min(ys)+1})')
    # filet or horizontal du bandeau
    filets = [y for y in range(0, 400) if sum(1 for x in range(0, w, 2) if est_or(px[x, y])) > 150]
    print(f'   filet or horizontal sous le bandeau : rangées {filets if filets else "AUCUNE"}')
    # tenue du cadre or : valeur du bord gauche à plusieurs hauteurs
    print('   bord or gauche (x=%d) :' % bordx,
          [(y, px[bordx, y]) for y in range(0, h, max(1, h // 9)) if est_or(px[bordx, y])])
    # couche globale : luminance moyenne et densité d'encre par bande
    for bn, (ya, yb) in {'bandeau+décor': (0, 450 if 'REF' in nom else 520),
                         'panneau': (452 if 'REF' in nom else 522, 2078 if 'REF' in nom else 2196),
                         'écran entier': (0, h)}.items():
        pts = [(x, y) for y in range(ya, yb, 3) for x in range(0, w, 3)]
        ls = [lum(px[p]) for p in pts]
        moy = sum(ls) / len(ls)
        dens = sum(1 for v in ls if v > 60) / len(ls)
        print(f'   {bn:14s} L moyenne {moy:5.1f}   densité d\'encre (L>60) {dens*100:4.1f} %')
