#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m1 — repères et structure verticale du panneau (réf cadre 140 vs captures).

Contrôle positif : la LARGEUR du panneau (encadrement or) doit être ~égale (même 1080 px
pour 300 px CSS des deux côtés, facteur x3,6) — si elle ne l'est pas, l'échelle est fausse
et aucune mesure de ce rapport ne vaut.
Contrôle négatif : la HAUTEUR d'écran (2102 / 2400 / 1920) DOIT différer — un détecteur qui
rend les mêmes bornes sur les trois ne lit pas les bons fichiers.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
CAP = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/'


def est_or(p):
    r, g, b = p
    return r > 140 and g > 100 and b < 120 and r - b > 50


def cadre_or(im):
    """bbox de l'encadrement or du panneau.

    ⚠️ `est_or` est AVEUGLE sous L ≈ 60 : sur la capture, le montant s'éteint jusqu'à
    (41,36,32) avant de se refermer, et ce `y1` s'arrête donc à l'EXTINCTION, pas au bord
    bas. Le vrai bord bas (y 2379 en 2400, y 1899 en 1920) est mesuré par m9, au critère
    « chaud et plus clair que le fond du même x 40 px plus haut ». Ne pas conclure
    « absent » depuis ce script.
    """
    w, h = im.size
    px = im.load()
    cols = [x for x in range(w) if sum(1 for y in range(0, h, 2) if est_or(px[x, y])) > 300]
    rows = [y for y in range(h) if sum(1 for x in range(0, w, 2) if est_or(px[x, y])) > 400]
    x0, x1 = min(cols), max(cols)
    y0 = min(rows)
    # bord bas : dernière rangée or large SOUS le bouton (cherchée sur la colonne du bord)
    ys = [y for y in range(h) if est_or(px[x0 + 1, y])]
    y1 = max(ys)
    return x0, y0, x1, y1


def bords_h(im, x0, x1, y0, y1, seuil=38, part=0.5):
    """rangées « bord » : > part de la bande au-dessus du seuil de luminance."""
    px = im.load()
    n_ech = len(range(x0, x1, 2))
    segs = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1, 2) if sum(px[x, y]) / 3 > seuil)
        if n > n_ech * part:
            if segs and y - segs[-1][1] <= 1:
                segs[-1][1] = y
            else:
                segs.append([y, y])
    return [(a, b) for a, b in segs]


for nom, chemin in [('REF cadre140', REF),
                    ('CAP 1080x2400', CAP + 'E10_Filire_1080x2400.png'),
                    ('CAP 1080x1920', CAP + 'E10_Filire_1080x1920.png')]:
    im = Image.open(chemin).convert('RGB')
    print(f'== {nom}  fichier={chemin.split("/")[-1]}  taille={im.size[0]}x{im.size[1]}')
    x0, y0, x1, y1 = cadre_or(im)
    print(f'   panneau or : x {x0}..{x1} (largeur {x1-x0+1})   y {y0}..{y1} (hauteur {y1-y0+1})')
    segs = bords_h(im, 60, 1020, y0, min(y1 + 4, im.size[1]))
    noms = ['panneau.haut', 'plaque.haut', 'plaque.regle-or', 'compteurs.haut',
            'compteurs.bas', 'chaine.haut', 'chaine.bas', 'note.haut', 'note.bas',
            'geste.haut', 'geste.bas', 'panneau.bas']
    gros = [s for s in segs if s[1] - s[0] >= 1]  # bords pleins (≥2 px)
    for i, (a, b) in enumerate(gros):
        et = noms[i] if i < len(noms) else f'?{i}'
        print(f'   {et:18s} y {a}..{b}  (ép {b-a+1})')
