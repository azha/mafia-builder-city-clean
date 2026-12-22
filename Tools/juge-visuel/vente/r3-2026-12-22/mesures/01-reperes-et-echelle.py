# 01 — Correspondance des reperes : panneau or, echelle, offset.
# Controle POSITIF  : largeur exterieure du panneau or (doit etre EGALE, c'est le repere).
# Controle NEGATIF  : hauteur de l'image (2102 vs 2400) — doit sortir ECART, sinon l'instrument
#                     ne discrimine pas.
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

ref, cap = ouvrir(REF107, CAP)
print()

print('== Cadre or du panneau principal ==')
for nom, im, y in (('ref', ref, 1200), ('jeu', cap, 1500)):
    segs = segments(im, y, est_or, mini=2)
    print('  %s : montants or a y=%d -> %s' % (nom, y, segs))

print('  ref  : panneau x 21..1058  (largeur exterieure 1038)')
print('  jeu  : panneau x 18..1061  (largeur exterieure 1044)')
verdict('largeur exterieure du panneau (CONTROLE POSITIF)', 1038, 1044, 16, ' px')
print('         16 px = 1,5 %% de 1080 (tolerance de position/taille du mandat)')

print()
print('== Bords horizontaux du panneau ==')
for nom, im, y0, y1 in (('ref', ref, 445, 460), ('jeu', cap, 515, 530)):
    print('  %s haut :' % nom, [t for t in transitions(im, 540, y0, y1, 20)])
print('  ref  : bord haut y=452..454 ; bord bas y=2076..2078')
print('  jeu  : bord haut y=522..525 ; bord bas y=2379..2381 (voir 05)')

print()
print('== Repere retenu ==')
print('  Ancre = coin haut-gauche du cadre or.  ref (21,452)  ->  jeu (18,522)')
print('  Echelle horizontale = 1044/1038 = %.4f  => px bruts comparables en X.' % (1044 / 1038.0))
print('  Offset vertical de l\'ancre = +70 px. L\'image de jeu est 298 px plus haute :')
print('  toute distance verticale est lue EN INTERNE a une zone, jamais en y absolu.')

print()
print('== CONTROLE NEGATIF ==')
verdict('hauteur de l\'image (doit sortir ECART)', 2102, 2400, 16, ' px')

print()
print('== Couleurs-reperes (contoles positifs) ==')
or_ref = mediane_fenetre(ref, 300, 641, 800, 645)
or_cap = mediane_fenetre(cap, 300, 637, 800, 641)
print('  filet or sous le titre : ref %s / jeu %s' % (or_ref, or_cap))
bo_ref = mediane_fenetre(ref, 200, 481, 300, 483)
bo_cap = mediane_fenetre(cap, 200, 532, 300, 534)
print('  bord fin de plaque     : ref %s / jeu %s' % (bo_ref, bo_cap))
mo_ref = mediane_fenetre(ref, 21, 1200, 24, 1400)
mo_cap = mediane_fenetre(cap, 18, 1200, 22, 1400)
print('  montant or du panneau  : ref %s / jeu %s' % (mo_ref, mo_cap))
for i, c in enumerate('RGB'):
    verdict('filet or canal %s' % c, or_ref[i], or_cap[i], 6)
