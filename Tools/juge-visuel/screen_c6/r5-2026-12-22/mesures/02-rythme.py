"""02 — Rythme vertical : les frontières de boîtes (liseré #2a3648 et or #b08d3e) sous le cerne.
Origine : coin haut-gauche du cerne (01-reperes). Toute distance est donnée en px ET en % de la
LARGEUR du cerne (1038 réf / 1044 jeu) — la seule unité comparable (dossier : rapport 1,00).
Contrôle positif : la largeur du cerne (déjà vue égale à ±6 px) sert d'étalon ; on la réimprime.
Contrôle négatif : on imprime aussi une ligne qu'on SAIT différente (bas du panneau).
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

ANCRE = {'REF113': (21, 452, 1058, 2078), 'J03_2400': (18, 522, 1061, None),
         'J05_2400': (18, 522, 1061, None), 'J03_1920': (18, 421, 1061, None),
         'J05_1920': (18, 421, 1061, None), 'J05_BAS_1920': (18, 421, 1061, None)}

LISERE = dehex('2a3648')
OR = dehex('b08d3e')

def frontieres(im, cle):
    x0, y0, x1, _ = ANCRE[cle]
    px = im.load()
    H = im.size[1]
    dedans = range(x0 + 40, x1 - 39)
    out = []
    for y in range(y0, H):
        nl = sum(1 for x in dedans if proche(px[x, y], LISERE, 26))
        no = sum(1 for x in dedans if proche(px[x, y], OR, 60))
        t = len(dedans)
        if nl > .70 * t or no > .70 * t:
            out.append((y, 'liseré' if nl > no else 'or'))
    # fusionner les bandes contiguës
    bandes, cur = [], None
    for y, k in out:
        if cur and y == cur[1] + 1 and k == cur[2]:
            cur = (cur[0], y, k)
        else:
            if cur: bandes.append(cur)
            cur = (y, y, k)
    if cur: bandes.append(cur)
    return bandes

print('== 02 rythme vertical ==')
for cle in ('REF113', 'J03_2400', 'J05_2400'):
    im = ouvrir(cle)
    x0, y0, x1, _ = ANCRE[cle]
    L = x1 - x0 + 1
    print('  étalon (contrôle positif) : largeur du cerne = %d px' % L)
    print('  %-10s %8s %8s %8s  %s' % ('type', 'y', 'y-y0', '%L', 'épaisseur'))
    for a, b, k in frontieres(im, cle):
        print('  %-10s %8d %8d %8.2f  %d px' % (k, a, a - y0, 100.0 * (a - y0) / L, b - a + 1))
    print()
