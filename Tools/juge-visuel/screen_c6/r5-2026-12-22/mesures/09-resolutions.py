"""09 — Autres résolutions. 1) ce qui change entre la vue haute et la vue « bas » de J05 à 1920 ;
2) proportions conservées (tout en % de la largeur du cerne) ; 3) rien de coupé au bord de la
fenêtre de liste ; 4) recouvrement par le dock.
Contrôle positif : hors de la fenêtre de liste, les deux captures J05 1920 doivent être IDENTIQUES
au pixel (seule la liste défile). Contrôle négatif : dans la fenêtre, elles doivent DIFFÉRER.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

a = ouvrir('J05_1920'); b = ouvrir('J05_BAS_1920')
pa, pb = a.load(), b.load()
LISTE = (47, 854, 1033, 1293)   # fenêtre de liste à 1920 (liseré 851..853 / 1294..1296)

def diff(x0, y0, x1, y1):
    n = 0
    for y in range(y0, y1 + 1, 2):
        for x in range(x0, x1 + 1, 2):
            if sum(abs(pa[x, y][k] - pb[x, y][k]) for k in range(3)) > 10: n += 1
    return n

print('\nCONTRÔLE POSITIF — hors fenêtre de liste, J05 1920 haut vs bas')
print('   bandeau+enseigne+compteurs y 0..850  : %d px différents' % diff(0, 0, 1079, 850))
print('   pann + dock            y 1300..1919  : %d px différents' % diff(0, 1300, 1079, 1919))
print('CONTRÔLE NÉGATIF — dans la fenêtre de liste')
print('   liste %s : %d px différents' % (LISTE, diff(*LISTE)))

print('\nCOURSE RÉELLE DU DÉFILEMENT (décalage vertical du bloc « Palier »)')
def haut_bloc(im, nom):
    px = im.load()
    for y in range(856, 1292):
        n = sum(1 for x in range(120, 980, 4) if proche(px[x, y], dehex('111823'), 14))
        if n > 150:
            print('   %-14s haut du bloc Palier à y=%d' % (nom, y)); return y
    print('   %-14s bloc Palier non trouvé' % nom); return None
ya = haut_bloc(a, 'J05 1920'); yb = haut_bloc(b, 'J05 bas 1920')
if ya and yb: print('   course = %d px (%.2f %%L)' % (ya - yb, 100.0 * (ya - yb) / 1044))

print('\nRIEN DE COUPÉ — première et dernière ligne d\'encre DANS la fenêtre de liste')
def lignes_bord(im, nom):
    px = im.load()
    x0, y0, x1, y1 = LISTE
    f = dehex('0d0d0d')
    prem = der = None
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0 + 4, x1 - 3) if sum(abs(px[x, y][k] - f[k]) for k in range(3)) > 28)
        if n > 3:
            if prem is None: prem = y
            der = y
    print('   %-14s encre de y=%d à y=%d  (fenêtre %d..%d ; marge haute %d px, basse %d px)'
          % (nom, prem, der, y0, y1, prem - y0, y1 - der))
lignes_bord(a, 'J05 1920'); lignes_bord(b, 'J05 bas 1920')

print('\nDOCK — où commence le chrome du shell, et ce que le panneau perd')
def dock(im, nom):
    px = im.load(); H = im.size[1]
    for y in range(H - 1, 1200, -1):
        n = sum(1 for x in range(100, 980, 4) if sum(px[x, y]) > 150)
        if n > 60:
            pass
    # le dock : les pastilles rondes ; on repère la 1ʳᵉ ligne où le fond cesse d'être le panneau
    print('   %-14s (repère visuel : pastilles du dock, libellés EMPIRE/FAMILLE/FILIÈRE/PLUS)' % nom)
dock(a, 'J05 1920')
for cle in ('J03_2400', 'J03_1920', 'J05_2400', 'J05_1920'):
    im = ouvrir(cle); px = im.load(); H = im.size[1]
    # dernière ligne portant le liseré or du cerne sur ses montants
    der = None
    for y in range(H - 1, 0, -1):
        if proche(px[19, y], dehex('b08d3e'), 70) or proche(px[1060, y], dehex('b08d3e'), 70):
            der = y; break
    print('   %-10s dernier pixel d\'or d\'un montant du cerne : y=%d sur %d (il manque %d px au pied)'
          % (cle, der, H, H - 1 - der))
