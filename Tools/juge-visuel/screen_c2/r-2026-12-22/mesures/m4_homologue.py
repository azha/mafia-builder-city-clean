#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m4 — QUEL cadre est l'homologue du compte neuf ? 140 ou 141 (les deux états « vide »).

Critères MESURÉS, pas argumentés :
  (a) présence d'un GESTE au pied : deux rangées or (bord haut/bas du bouton) sous le panneau ;
  (b) nombre de lignes d'encre dans le 2ᵉ compteur (140 : « 00 » + « PROPRES » = 2 ;
      141 : « 00 » + « /4 » + « PROPRE AU BOUT » = 3) ;
  (c) nombre de lignes d'encre dans la boîte de chaîne vide.

Contrôle positif : le cadre 137 (= reference-1080x2102.png octet pour octet, md5 vérifié)
doit sortir avec un geste et une chaîne PLEINE — l'instrument sait voir la différence.
"""
import hashlib
from PIL import Image

CADRES = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c%d.png'
CAP = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E10_Filire_1080x2400.png'
REFCOM = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/screen_c2/reference-1080x2102.png'


def md5(p):
    return hashlib.md5(open(p, 'rb').read()).hexdigest()


def est_or(p):
    r, g, b = p
    return r > 140 and g > 100 and b < 120 and r - b > 50


def lum(p):
    return sum(p) / 3


def analyse(nom, chemin):
    im = Image.open(chemin).convert('RGB')
    w, h = im.size
    px = im.load()
    rows = []
    for y in range(h):
        n = sum(1 for x in range(0, w, 2) if est_or(px[x, y]))
        if n > 400:
            if rows and y - rows[-1][1] <= 2:
                rows[-1][1] = y
            else:
                rows.append([y, y])
    print(f'== {nom}  taille={w}x{h}  rangées or larges : {[(a,b) for a,b in rows]}')
    return im


print('md5 reference commitée :', md5(REFCOM))
print('md5 cadre 137 rendu    :', md5(CADRES % 137), '  (identiques ⇒ pipeline de rendu validé)')
for n in (137, 140, 141):
    analyse(f'cadre {n}', CADRES % n)
analyse('capture 2400', CAP)


def lignes_encre(chemin, x0, y0, x1, y1):
    im = Image.open(chemin).convert('RGB')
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
    return [(a, b) for a, b in runs if b - a >= 3]


# 2e compteur : même bande x pour 140 et 141 (même gabarit), bornes verticales de leur rangée
print('\n2e compteur, lignes d\'encre :')
print('  cadre 140 :', lignes_encre(CADRES % 140, 390, 682, 690, 789))
print('  cadre 141 :', lignes_encre(CADRES % 141, 390, 682, 690, 789))
print('  capture   :', lignes_encre(CAP, 388, 723, 692, 831))


def largeur_encre(chemin, x0, y0, x1, y1, seuil=60):
    im = Image.open(chemin).convert('RGB')
    px = im.load()
    xs = [x for y in range(y0, y1) for x in range(x0, x1) if lum(px[x, y]) > seuil]
    return (min(xs), max(xs), max(xs) - min(xs) + 1) if xs else None


# critère (b) : la largeur du LIBELLÉ du 2e compteur sépare 140 (« PROPRES ») de 141
# (« /4 PROPRE AU BOUT ») ; le compte de lignes, lui, ne les sépare pas (le « /4 » reste
# sur la ligne du chiffre).
print('\n2e compteur, largeur d\'encre du libellé (min, max, largeur) :')
print('  cadre 140 :', largeur_encre(CADRES % 140, 390, 755, 690, 785))
print('  cadre 141 :', largeur_encre(CADRES % 141, 390, 755, 690, 785))
print('  capture   :', largeur_encre(CAP, 388, 793, 692, 815))
