"""11 — MATIÈRE : les effets, mesurés sur leur EFFET (pixels), pas sur un réglage.
a) halo interne cyan des fenêtres de compteur (CSS : box-shadow inset 0 0 10px #7fd4d91f) ;
b) halo des chiffres (CSS : text-shadow 0 0 8px #7fd4d999) ;
c) fond du panneau (CSS : radial or en haut à 22 %, radial cyan en bas à 96 %, dégradé linéaire).
Contrôle positif : sur la RÉFÉRENCE, (a) et (b) doivent être NON NULS et de signe cyan (B>R) ;
si l'instrument ne les voit pas sur la maquette, il ne peut rien conclure sur le jeu.
Contrôle négatif : la même sonde posée sur un aplat de carte (#111823, sans halo déclaré) doit
rendre un écart nul.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

ref = ouvrir('REF113'); j03 = ouvrir('J03_2400')

print('\n(a) HALO INTERNE DE LA FENÊTRE — profil horizontal à mi-hauteur, hors chiffres')
def profil(im, nom, y, x0, x1):
    px = im.load()
    pts = [(x, mediane_fenetre(im, x, y - 3, x + 3, y + 3)) for x in range(x0, x1, 14)]
    print('   %s (y=%d)' % (nom, y))
    print('      ' + '  '.join('%d:%s' % (x, hexa(c)) for x, c in pts))
    bord = pts[0][1]; mid = pts[len(pts) // 2][1]
    print('      bord=%s  milieu=%s  Δ(bord−milieu)=%s   (B−R au bord = %+d)'
          % (hexa(bord), hexa(mid), tuple(bord[k] - mid[k] for k in range(3)), bord[2] - bord[0]))
profil(ref, 'RÉF fen2 « 01 / DÉJÀ PRISES »', 690, 390, 690)
profil(j03, 'J03 fen2 « — / DÉJÀ PRISES »', 790, 389, 691)
print('   contrôle négatif (aplat de carte sans halo déclaré) :')
profil(ref, 'RÉF carte 2 (aplat)', 1185, 90, 980)

print('\n(b) HALO DU CHIFFRE — anneau autour de « 01 » / « 00 » du 3ᵉ compteur')
def anneau(im, nom, bb, fond):
    x0, y0, x1, y1 = bb
    for d in (4, 8, 14, 22):
        c = []
        for x in range(x0 - d, x1 + d + 1):
            for y in (y0 - d, y1 + d):
                if 0 <= x < im.size[0] and 0 <= y < im.size[1]: c.append(im.load()[x, y])
        med = tuple(sorted(v[k] for v in c)[len(c) // 2] for k in range(3))
        print('      %-26s d=%2d px : %s  Δ/fond=%s' % (nom, d, hexa(med), tuple(med[k] - fond[k] for k in range(3))))
anneau(ref, 'RÉF « 01 » (fen3)', (835, 700, 905, 739), dehex('0a0e16'))
anneau(j03, 'J03 « 00 » (fen3)', (843, 812, 908, 850), dehex('0d0d16'))

print('\n(c) FOND DU PANNEAU — colonne libre entre le cerne et les boîtes')
def colonne(im, nom, x, ys):
    print('   %s (x=%d)' % (nom, x))
    print('      ' + '  '.join('%d:%s' % (y, hexa(mediane_fenetre(im, x - 3, y, x + 3, y + 4))) for y in ys))
colonne(ref, 'RÉF', 33, [470, 560, 660, 760, 860, 1100, 1400, 1700, 1900, 2050])
colonne(j03, 'J03', 31, [540, 630, 740, 840, 940, 1180, 1480, 1780, 1960, 2180])
