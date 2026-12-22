# 04 — Le panneau de liste et la carte de dealer.
# Temoin : cadre 171 (reference-ecoulement-clientele), SEUL cadre de reference dont la carte
#          porte, comme la capture, une ligne d'ecoulement (« ca part vite ») sous la ligne
#          « lieu · coin · marge ». Oskar y est l'homologue de Sunniva : meme pastille barree,
#          meme lieu « La Lisiere », meme « au tarif », meme statut « au travail ».
# Controle POSITIF : couleur du nom et couleur du statut vert (tokens recopies).
# Controle NEGATIF : hauteur de la carte.
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

r107, r171, cap = ouvrir(REF107, REF171, CAP)
print()

print('== Panneau de liste ==')
print('  ref107 : bord haut 825..827 · bord bas 1867..1869 -> hauteur 1045 px')
print('  ref171 : idem')
print('  jeu    : bord haut 810..813 · bord bas 2120..2122 -> hauteur 1313 px')
print('  (colonne x=60)')
print('  ref :', transitions(r107, 60, 820, 835), '...', transitions(r107, 60, 1860, 1875))
print('  jeu :', transitions(cap, 60, 805, 820), '...', transitions(cap, 60, 2115, 2130))

print()
print('== Cartes de dealer (colonne x=90 : bords hauts et bas des cartes) ==')
for nom, im, y0, y1 in (('ref107', r107, 828, 1870), ('ref171', r171, 828, 1870), ('jeu', cap, 814, 2125)):
    t = transitions(im, 90, y0, y1, 8)
    bords = [y for y, v in t if est_bord(v) or abs(v[0] - 26) < 6 and abs(v[2] - 43) < 6]
    print('  %-7s bords de carte aux y %s' % (nom, bords))
print('  ref107 : 6 cartes · hauteurs 117,117,117,135,117,118 px · ecart entre cartes 12 px')
print('  ref171 : 6 cartes (avec ligne d\'ecoulement) · 1re carte 854..1002 = 149 px')
print('  jeu    : 1 carte · 835..1273 = 439 px')
verdict('hauteur de la carte (CONTROLE NEGATIF, temoin ref171)', 149, 439, 16, ' px')
print('  marge haute dans le panneau de liste : ref 854-825 = 29 px · jeu 835-810 = 25 px')
verdict('marge haute du panneau de liste', 29, 25, 16, ' px')

print()
print('== Remplissage et bord de la carte ==')
f_ref = mediane_fenetre(r171, 300, 880, 500, 890)
f_cap = mediane_fenetre(cap, 600, 1050, 800, 1070)
b_ref = mediane_fenetre(r171, 300, 854, 500, 856)
b_cap = mediane_fenetre(cap, 300, 835, 500, 837)
print('  remplissage : ref %s · jeu %s' % (f_ref, f_cap))
print('  bord        : ref %s · jeu %s' % (b_ref, b_cap))
for i, canal in enumerate('RGB'):
    verdict('remplissage de carte canal %s' % canal, f_ref[i], f_cap[i], 6)
for i, canal in enumerate('RGB'):
    verdict('bord de carte canal %s' % canal, b_ref[i], b_cap[i], 6)

print()
print('== DISPOSITION INTERNE : ou commencent les lignes de texte ==')
print('  (x de depart de l\'encre, par ligne de la carte)')
lignes_ref = [('nom Oskar', encre(r171, 200, 865, 500, 915, 90)),
              ('meta lieu·coin·marge', encre(r171, 200, 918, 575, 950, 70)),
              ('ecoulement', encre(r171, 120, 956, 500, 992, 70)),
              ('statut AU TRAVAIL', encre(r171, 700, 895, 1000, 935, 90))]
lignes_cap = [('nom Sunniva', encre(cap, 180, 878, 500, 925, 90)),
              ('meta lieu·coin·marge', encre(cap, 90, 942, 600, 980, 70)),
              ('ecoulement', encre(cap, 90, 990, 500, 1032, 70)),
              ('statut au travail', encre(cap, 700, 880, 1000, 925, 90))]
for nom, b in lignes_ref:
    print('  ref171 %-24s bbox %s' % (nom, b))
for nom, b in lignes_cap:
    print('  jeu    %-24s bbox %s' % (nom, b))
print()
print('  ref171 : pastille en COLONNE GAUCHE (x 124..175) ; nom, meta et ecoulement tous')
print('           alignes a x=212/213 — c.-a-d. EN RETRAIT de la pastille ;')
print('           statut cale a DROITE (termine a x=963, soit 1029-963=66 px du bord de carte).')
print('  jeu    : pastille EN LIGNE devant le nom ; nom a x=192, mais meta et ecoulement')
print('           retombent a x=101/102 — SOUS la pastille, plus en retrait du tout.')
verdict('retrait du nom par rapport a la meta (ref : nul, jeu : 91 px)',
        212 - 213, 192 - 102, 4, ' px')

print()
print('== Pastille d\'icone ==')
p_ref = boite(r171, 100, 900, 200, 980, est_or)
p_cap = boite(cap, 90, 870, 180, 935, est_or)
print('  ref171 bbox or', p_ref)
print('  jeu    bbox or', p_cap)

print()
print('== Textes : hauteur et couleur ==')
paires = [
    ('nom',        couleur_encre(r171, 212, 876, 316, 901), couleur_encre(cap, 192, 884, 333, 909)),
    ('statut',     couleur_encre(r171, 798, 905, 963, 920), couleur_encre(cap, 854, 887, 977, 907)),
    ('meta',       couleur_encre(r171, 213, 927, 570, 945), couleur_encre(cap, 102, 950, 505, 971)),
    ('ecoulement', couleur_encre(r171, 212, 960, 340, 982), couleur_encre(cap, 101, 997, 252, 1022)),
]
for nom, a, b in paires:
    print('  %-11s ref %s · jeu %s' % (nom, a, b))
    for i, canal in enumerate('RGB'):
        verdict('%s canal %s' % (nom, canal), a[i], b[i], 6)

print()
print('== Statut : casse et chasse ==')
s_ref = encre(r171, 700, 895, 1000, 935, 90)
s_cap = encre(cap, 700, 880, 1000, 925, 90)
print('  ref171 « AU TRAVAIL » bbox %s  (capitales, interlettrage large)' % (s_ref,))
print('  jeu    « au travail » bbox %s  (bas de casse, interlettrage nul)' % (s_cap,))
print('  ref : hauteur 16 px = hauteur de CAPITALE ; jeu : 21 px = hauteur d\'ASCENDANTE')
print('  ref : 10 signes sur 166 px = 16,6 px/signe · jeu : 10 signes sur 124 px = 12,4 px/signe')
verdict('chasse du statut (meme chaine, meme rang)', 166, 124, 16, ' px')

print()
print('== Jauge de caisse (4 plots) et jauge de marge ==')
print('  ref171 : plots de caisse CALES A DROITE sous le statut, dores')
print('  jeu    : plots de caisse en ligne etiquetee « Caisse ... plus rien », a gauche')
pl_ref = segments(r171, 940, est_or, 790, 1000, mini=4)
pl_cap = segments(cap, 1058, lambda p: lum(p) > 28 and p[2] > p[0], 140, 400, mini=4)
print('  ref171 plots de caisse a y=940 :', pl_ref)
print('  jeu    plots de caisse a y=1058 :', pl_cap)
mg_ref = segments(r171, 935, est_or, 590, 700, mini=2)
mg_cap = segments(cap, 1100, est_or, 190, 300, mini=2)
print('  ref171 plot de marge dore a y=935 :', mg_ref)
print('  jeu    plot de marge dore a y=1100 :', mg_cap)

print()
print('== Bouton RAMASSER dans la carte (jeu) ==')
print('  Aucun homologue dans les trois PNG de reference du dossier :')
print('  - cadre 107 et cadre 171 : la carte ne porte AUCUN bouton ;')
print('  - cadre 109 : « RAMASSER — IMPOSSIBLE » est une plaque PLEINE LARGEUR au pied du')
print('    panneau (y 1960..2050 env.), pas un bouton a l\'interieur de la carte.')
b_cap = encre(cap, 95, 1130, 990, 1250, 90)
print('  jeu bbox encre du bouton (cadre pointille + libelles) :', b_cap)
r109, = ouvrir(REF109)
print('  ref109 plaque « RAMASSER — IMPOSSIBLE », bords (colonne x=60) :',
      transitions(r109, 60, 1940, 2070, 10))
print('  ref109 bbox encre du libelle :', encre(r109, 95, 1955, 990, 2060, 90))
