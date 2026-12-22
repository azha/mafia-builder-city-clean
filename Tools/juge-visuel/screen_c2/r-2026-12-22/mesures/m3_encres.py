#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m3 — encres : lignes de texte DÉCOUPÉES automatiquement dans chaque boîte de m1.

Méthode : dans la boîte (bornes de m1, bords exclus), « encre » = pixel dont la luminance
dépasse de +25 la médiane de la boîte. Les rangées encrées contiguës font une LIGNE. Pour
chaque ligne : bbox, hauteur d'encre, couleur médiane des 20 % de pixels les plus clairs
(hors frange d'anti-crénelage), contraste WCAG sur le fond médian de la boîte.

Contrôle positif : les encres (or du titre, cyan des chiffres, gris des libellés) doivent
sortir IDENTIQUES à quelques unités près — c'est la preuve que l'instrument lit la même
chose des deux côtés.
Contrôle négatif : or (242,201,107) et cyan (127,212,217) doivent être séparés par
l'instrument — deux familles de teinte distinctes.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
CAP = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E10_Filire_1080x2400.png'

BOITES = {
    'REF': {'plaque': (60, 484, 1020, 639), 'compteur1': (52, 682, 359, 789),
            'chaine': (60, 828, 1020, 1610), 'note': (60, 1650, 1020, 1916),
            'geste': (60, 1955, 1020, 2043), 'pied-panneau': (60, 2047, 1020, 2075)},
    'CAP': {'plaque': (60, 543, 1020, 679), 'compteur1': (48, 723, 358, 831),
            'chaine': (60, 871, 1020, 1647), 'note': (60, 1688, 1020, 1921),
            'geste': (60, 1961, 1020, 2048), 'pied-panneau': (60, 2053, 1020, 2192)},
}


def lum(p):
    return (p[0] + p[1] + p[2]) / 3


def rel_lum(p):
    def f(c):
        c /= 255
        return c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(p[0]) + 0.7152 * f(p[1]) + 0.0722 * f(p[2])


def contraste(a, b):
    la, lb = rel_lum(a), rel_lum(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)


SEUIL = 60  # cf. m6/m10 : la référence pose un HALO autour des chiffres des compteurs (L jusqu'à
# 35 à 4 px du glyphe), la capture n'en pose aucun. Un seuil « fond + 25 » (≈ 40) inclut donc le
# halo d'un seul côté et GONFLE surtout les LARGEURS : « 00 » sort à 187 px au seuil fond+25 et à
# 69 px au seuil 60 — une mesure de chasse prise là serait fausse de 170 %. Seuil absolu 60 :
# au-dessus de tout halo (35), très au-dessous de toute encre (≥ 131).
# ⚠️ Et une bbox de LIGNE n'est pas une hauteur de capitale : la ligne « INJECTER » fait 29 px à
# cause du jambage du J, « BLANCHIR » 25 px sans jambage. Les hauteurs de capitale du rapport
# viennent de m6, sur une capitale isolée — jamais d'ici.


def lignes(im, nom, x0, y0, x1, y1):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1)]
    vals = sorted((lum(px[p]) for p in pts))
    fond_l = max(vals[len(vals) // 2] + 25, SEUIL) - 25
    fond = sorted((px[p] for p in pts), key=lum)[len(pts) // 2]
    print(f'   [{nom}] boîte x {x0}..{x1} y {y0}..{y1}  fond médian={fond} (L={fond_l:.0f})')
    runs = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > fond_l + 25)
        if n >= 3:
            if runs and y - runs[-1][1] <= 2:
                runs[-1][1] = y
            else:
                runs.append([y, y])
    for a, b in runs:
        if b - a < 3:
            continue
        enc = [(x, y) for y in range(a, b + 1) for x in range(x0, x1) if lum(px[x, y]) > fond_l + 25]
        xs = [p[0] for p in enc]
        enc.sort(key=lambda p: -lum(px[p]))
        top = enc[:max(1, len(enc) // 5)]
        med = sorted((px[p] for p in top), key=lum)[len(top) // 2]
        print(f'      ligne y {a}..{b}  h={b-a+1:3d}  x {min(xs)}..{max(xs)} (larg {max(xs)-min(xs)+1:3d}, '
              f'centre {(min(xs)+max(xs))//2})  encre={med}  contraste {contraste(med, fond):.2f}:1')


for nom, chemin, cle in [('REF cadre140', REF, 'REF'), ('CAP 2400', CAP, 'CAP')]:
    im = Image.open(chemin).convert('RGB')
    print(f'== {nom}  taille={im.size[0]}x{im.size[1]}')
    for b, bornes in BOITES[cle].items():
        lignes(im, b, *bornes)
