"""03 — Lignes de texte : pour chaque zone (bornes issues de 02), bbox d'encre de chaque ligne,
hauteur d'encre, et couleur du 95ᵉ centile de luminance des pixels d'encre (le cœur du trait ;
la médiane d'un glyphe mince ne touche jamais la couleur nominale).
Contrôle positif : la zone « enseigne » de la référence doit rendre la couleur du jeton CSS
#f2c96b pour le titre (±8/255) — si l'instrument ne retrouve pas un jeton connu, il ne mesure rien.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def lignes(im, x0, y0, x1, y1, fond, tol=26, creux=3):
    px = im.load()
    actifs = []
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0, x1 + 1) if sum(abs(px[x, y][k] - fond[k]) for k in range(3)) > tol)
        actifs.append((y, n))
    out, cur, vide = [], None, 0
    for y, n in actifs:
        if n > 0:
            if cur is None:
                cur = [y, y]
            else:
                cur[1] = y
            vide = 0
        elif cur is not None:
            vide += 1
            if vide > creux:
                out.append(tuple(cur)); cur = None
    if cur: out.append(tuple(cur))
    res = []
    for a, b in out:
        xs = [x for y in range(a, b + 1) for x in range(x0, x1 + 1)
              if sum(abs(px[x, y][k] - fond[k]) for k in range(3)) > tol]
        if not xs: continue
        pts = [px[x, y] for y in range(a, b + 1) for x in range(x0, x1 + 1)
               if sum(abs(px[x, y][k] - fond[k]) for k in range(3)) > tol]
        pts.sort(key=lum)
        coeur = pts[int(.95 * (len(pts) - 1))]
        res.append(dict(y0=a, y1=b, h=b - a + 1, x0=min(xs), x1=max(xs), coeur=coeur, n=len(pts)))
    return res

def montrer(titre, im, box, fond, tol=26, creux=3):
    print('  --- %s  zone=%s fond=%s' % (titre, box, hexa(fond)))
    for l in lignes(im, box[0], box[1], box[2], box[3], fond, tol, creux):
        print('      y %4d..%-4d h=%3d  x %4d..%-4d larg=%4d  cœur=%s  n=%d'
              % (l['y0'], l['y1'], l['h'], l['x0'], l['x1'], l['x1'] - l['x0'] + 1, hexa(l['coeur']), l['n']))

print('== 03 lignes de texte ==')
ref = ouvrir('REF113')
j03 = ouvrir('J03_2400')
j05 = ouvrir('J05_2400')

print('\n[RÉF #113] enseigne (entre liseré haut 481 et or 640)')
montrer('enseigne', ref, (70, 486, 1010, 636), mediane_fenetre(ref, 80, 500, 120, 520))
print('\n[J03] enseigne (entre liseré 551 et or 727)')
montrer('enseigne', j03, (70, 556, 1010, 723), mediane_fenetre(j03, 80, 570, 120, 590))
print('\n[J05] enseigne')
montrer('enseigne', j05, (70, 556, 1010, 723), mediane_fenetre(j05, 80, 570, 120, 590))

print('\n[RÉF] compteur gauche (fen 1)')
montrer('fen1', ref, (60, 684, 350, 788), dehex('0a0e16'))
print('\n[J03] compteur gauche')
montrer('fen1', j03, (60, 772, 350, 912), mediane_fenetre(j03, 70, 790, 110, 810))
print('\n[J05] compteur gauche')
montrer('fen1', j05, (60, 772, 350, 912), mediane_fenetre(j05, 70, 790, 110, 810))

print('\nCONTRÔLE POSITIF : le titre de la référence doit rendre #f2c96b')
