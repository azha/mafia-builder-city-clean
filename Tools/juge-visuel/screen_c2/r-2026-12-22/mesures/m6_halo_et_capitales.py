#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m6 — (a) le HALO autour des encres (profil de luminance à d px du glyphe),
        (b) la hauteur de CAPITALE du libellé du geste (deux mots tout-capitales sans
            accent ni jambage : « INJECTER » / « BLANCHIR » — donc comparables).

Contrôle positif : à 40 px du glyphe, les deux images doivent retrouver le MÊME fond de
boîte (à quelques unités) — sinon le profil mesure un fond, pas un halo.
Contrôle négatif : sur le glyphe même (d=0) les deux doivent monter à ~185 — l'instrument
voit bien l'encre des deux côtés.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
CAP = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E10_Filire_1080x2400.png'


def lum(p):
    return sum(p) / 3


def profil(im, nom, y0, y1, xg0, xg1, dmax=44):
    """profil médian de luminance à droite du bloc d'encre [xg0..xg1], par distance d."""
    px = im.load()
    print(f'   {nom} (bande y {y0}..{y1}, encre x {xg0}..{xg1})')
    out = []
    for d in (0, 4, 8, 12, 16, 24, 32, dmax):
        if d == 0:   # contrôle négatif : sur le glyphe, le MAX de la bande doit être ~185
            m = max(lum(px[x, y]) for y in range(y0, y1) for x in range(xg0, xg1))
            out.append((0, round(m)))
            continue
        vals = []
        for x in (xg1 + d, xg0 - d):
            vals += [lum(px[x, y]) for y in range(y0, y1)]
        vals.sort()
        out.append((d, round(vals[int(len(vals) * 0.75)])))
    print('      L (3e quartile) par distance d au glyphe :', out)


for nom, chemin, box, dig, geste in [
        ('REF cadre140', REF, (679, 792), (701, 739, 161, 238), (1985, 2013, 450, 627)),
        ('CAP 2400', CAP, (720, 834), (744, 781, 156, 250), (1992, 2016, 437, 644))]:
    im = Image.open(chemin).convert('RGB')
    print(f'== {nom} taille={im.size[0]}x{im.size[1]}')
    y0, y1, x0, x1 = dig
    profil(im, 'halo des chiffres « 00 » du compteur 1', y0 + 6, y1 - 6, x0, x1)
    gy0, gy1, gx0, gx1 = geste
    print(f'   libellé du geste, BBOX DE LIGNE : y {gy0}..{gy1} = {gy1-gy0+1} px — '
          f'mais la ligne de la référence contient le jambage du J de INJECTER : cette '
          f'hauteur-là ne se compare pas.')


def haut_encre(im, x0, x1, y0, y1, seuil=60):
    px = im.load()
    ys = [y for y in range(y0, y1) for x in range(x0, x1) if lum(px[x, y]) > seuil]
    return (min(ys), max(ys), max(ys) - min(ys) + 1) if ys else None


def runs_h(px, y, a, b, seuil=100):
    out, cur = [], 0
    for x in range(a, b):
        if lum(px[x, y]) > seuil:
            cur += 1
        elif cur:
            out.append(cur)
            cur = 0
    return out


print('\n-- hauteurs de CAPITALE ISOLÉE (seuil 60, au-dessus de tout halo) --')
for nom, chemin, cap_geste, cap_titre, ymil_L, yemp_L, xL in [
        ('REF cadre140', REF, (450, 467, 1975, 2025), (326, 361, 500, 575), 537, 556, (320, 400)),
        ('CAP 2400', CAP, (437, 461, 1982, 2028), (349, 384, 560, 635), 600, 619, (343, 423))]:
    im = Image.open(chemin).convert('RGB')
    print(f'   {nom} ({im.size[0]}x{im.size[1]})')
    print(f'      1re capitale du geste (I de INJECTER / B de BLANCHIR) : {haut_encre(im, *cap_geste)}')
    print(f'      L de « La filière »                                  : {haut_encre(im, *cap_titre)}')
    px = im.load()
    print(f'      dessin du L : jambage à mi-hauteur {runs_h(px, ymil_L, *xL)} ; '
          f'empattement bas {runs_h(px, yemp_L, *xL)}')
