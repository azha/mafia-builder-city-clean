"""04 — Les trois fenêtres de compteurs : boîte, chiffre, libellé.
Fond mesuré (et non le jeton CSS) : la fenêtre porte un halo interne cyan, le jeton seul fait
passer le halo pour de l'encre. Couleur d'encre = MODE (couleur la plus fréquente) des pixels
d'encre, pas le 95ᵉ centile.
Contrôle positif : fond et liseré de la fenêtre de la RÉFÉRENCE doivent retrouver les jetons CSS
#0a0e16 et #2a3648 (±8/255).
Contrôle négatif : le chiffre doit, lui, rendre #7fd4d9 — une couleur très éloignée du fond.
"""
import sys, os, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def encre(im, x0, y0, x1, y1, fond, tol=40):
    px = im.load()
    c = collections.Counter()
    pts = []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            p = px[x, y]
            if sum(abs(p[k] - fond[k]) for k in range(3)) > tol:
                c[p] += 1; pts.append((x, y))
    if not pts: return None
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return dict(mode=c.most_common(1)[0][0], n=len(pts), bbox=(min(xs), min(ys), max(xs), max(ys)))

def bloc(im, nom, bx, lignes_y):
    x0, y0, x1, y1 = bx
    fond = mediane_fenetre(im, x0 + 6, y0 + 6, x0 + 26, y0 + 26)
    lis = mediane_fenetre(im, x0 - 1, y0 + 40, x0 + 1, y0 + 60)
    print('  %-16s boîte=%s  h=%d (%.2f %%L)  fond=%s  liseré=%s'
          % (nom, bx, y1 - y0 + 1, 100.0 * (y1 - y0 + 1) / L[nom[:3]], hexa(fond), hexa(lis)))
    for et, (a, b) in lignes_y:
        e = encre(im, x0 + 4, a, x1 - 4, b, fond)
        if e:
            bb = e['bbox']
            print('      %-10s encre=%s  bbox=%s  h=%d px (%.2f %%L)  larg=%d'
                  % (et, hexa(e['mode']), bb, bb[3] - bb[1] + 1,
                     100.0 * (bb[3] - bb[1] + 1) / L[nom[:3]], bb[2] - bb[0] + 1))

print('== 04 compteurs ==')
ref = ouvrir('REF113'); j03 = ouvrir('J03_2400'); j05 = ouvrir('J05_2400')
L = {'REF': 1038, 'J03': 1044, 'J05': 1044}

# bornes de boîte prises sur 02 : réf 679..792 ; jeu 767..916
print('\nRÉFÉRENCE #113 — fenêtres y 679..792')
for i, (a, b) in enumerate([(50, 362), (384, 696), (718, 1030)]):
    bloc(ref, 'REF fen%d' % (i + 1), (a, 679, b, 792), [('chiffre', (690, 755)), ('libellé', (756, 788))])
print('\nJ03 — fenêtres y 767..916')
for i, (a, b) in enumerate([(47, 360), (383, 697), (719, 1033)]):
    bloc(j03, 'J03 fen%d' % (i + 1), (a, 767, b, 916), [('chiffre', (780, 858)), ('libellé', (859, 890))])
print('\nJ05 — fenêtres y 767..916')
for i, (a, b) in enumerate([(47, 360), (383, 697), (719, 1033)]):
    bloc(j05, 'J05 fen%d' % (i + 1), (a, 767, b, 916), [('chiffre', (780, 858)), ('libellé', (859, 890))])

print('\nCONTRÔLES — jetons CSS attendus : fond #0a0e16, liseré #2a3648, chiffre #7fd4d9, libellé #8a979c')
