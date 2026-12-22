"""08 — Compléments : étiquette d'état isolée, voile de la liste repris sur de bons échantillons,
contrôle négatif honnête de l'instrument de contraste.
Le contrôle négatif de 07 (clé `capability.*`) a RATÉ : il rend 4,63:1, pas un contraste bas.
Il est remplacé ici par deux aplats que l'on SAIT quasi identiques (fond de liste / fond de carte).
"""
import sys, os, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def mode_bbox(im, x0, y0, x1, y1, fond, tol=34):
    px = im.load(); c = collections.Counter(); pts = []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            p = px[x, y]
            if sum(abs(p[k] - fond[k]) for k in range(3)) > tol:
                c[p] += 1; pts.append((x, y))
    if not pts: return None
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return c.most_common(1)[0][0], (min(xs), min(ys), max(xs), max(ys)), len(pts)

print('== 08 compléments ==')
ref = ouvrir('REF113'); j03 = ouvrir('J03_2400'); j05 = ouvrir('J05_2400')

print('\nÉTIQUETTE « VU » isolée (hors liseré de carte, hors coût)')
for n, im, z, f in (('RÉF carte2', ref, (900, 1098, 992, 1126), dehex('111823')),
                    ('RÉF carte3 (recule)', ref, (900, 1325, 992, 1352), dehex('111823')),
                    ('J03', j03, (905, 1000, 998, 1026), dehex('0d1622'))):
    r = mode_bbox(im, *z, f)
    m, b, k = r
    print('   %-20s encre=%s  bbox=%s  %dx%d px  n=%d' % (n, hexa(m), b, b[2] - b[0] + 1, b[3] - b[1] + 1, k))

print('\nVOILE INTERNE DE LA LISTE — échantillons comparables')
print('   J03 coin haut-gauche de la liste  = %s' % hexa(mediane_fenetre(j03, 58, 958, 74, 974)))
print('   J03 plein vide, loin de tout bord = %s' % hexa(mediane_fenetre(j03, 500, 1300, 560, 1340)))
print('   J05 coin haut-gauche de la liste  = %s' % hexa(mediane_fenetre(j05, 58, 958, 74, 974)))
print('   J05 plein vide, loin de tout bord = %s' % hexa(mediane_fenetre(j05, 500, 1030, 560, 1070)))
print('   RÉF coin haut-gauche de la liste  = %s' % hexa(mediane_fenetre(ref, 58, 833, 74, 849)))
print('   RÉF milieu de la bande libre      = %s' % hexa(mediane_fenetre(ref, 500, 833, 560, 849)))
print('   RÉF bas de la liste (hors cartes) = %s' % hexa(mediane_fenetre(ref, 500, 1820, 560, 1850)))

print('\nCONTRÔLE NÉGATIF (refait) — l\'instrument de contraste discrimine-t-il ?')
for n, a, b in (('deux aplats quasi égaux (liste/carte)', dehex('0d0f10'), dehex('111823')),
                ('crème sur bleu nuit (connu très haut)', dehex('eae0c8'), dehex('111823'))):
    print('   %-40s %.2f:1' % (n, contraste(a, b)))
