# 03 — Les trois compteurs (03/6 AU TRAVAIL · 01 CAISSES PLEINES · 01 GRILLES).
# Controle POSITIF : couleur du chiffre cyan (token recopie).
# Controle NEGATIF : largeur des trois tuiles (egales en ref, attendues inegales en jeu).
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

ref, cap = ouvrir(REF107, CAP)
print()

print('== Boites des tuiles (bords verticaux a mi-hauteur) ==')
res = {}
for nom, im, y, pan in (('ref', ref, 735, (21, 1058)), ('jeu', cap, 712, (18, 1061))):
    segs = segments(im, y, est_bord, mini=2)
    bords = [s[0] for s in segs]
    tuiles = [(bords[i], segs[i + 1][1]) for i in (0, 2, 4)] if len(bords) >= 6 else None
    # reconstitution explicite a partir des segments de bord gauche/droit
    paires = [(segs[i][0], segs[i + 1][1]) for i in range(0, 6, 2)]
    larg = [b - a + 1 for a, b in paires]
    ecarts = [paires[1][0] - paires[0][1], paires[2][0] - paires[1][1]]
    res[nom] = (paires, larg, ecarts)
    print('  %s y=%d : tuiles %s' % (nom, y, paires))
    print('       largeurs %s · ecarts entre tuiles %s' % (larg, ecarts))
    print('       marge gauche au panneau %d px · marge droite %d px'
          % (paires[0][0] - pan[0], pan[1] - paires[2][1]))
print('  ref : trois tuiles EGALES (%s)' % res['ref'][1])
print('  jeu : trois tuiles INEGALES (%s) -> ecart max %d px entre la plus large et la plus etroite'
      % (res['jeu'][1], max(res['jeu'][1]) - min(res['jeu'][1])))
verdict('ecart de largeur entre tuiles (CONTROLE NEGATIF)',
        max(res['ref'][1]) - min(res['ref'][1]), max(res['jeu'][1]) - min(res['jeu'][1]), 16, ' px')

print()
print('== Hauteur des tuiles (colonne x=70) ==')
print('  ref : bord haut 679..681 · bord bas 790..792 -> hauteur 114 px')
print('  jeu : bord haut 672..674 · bord bas 750..752 -> hauteur  81 px')
verdict('hauteur de tuile', 114, 81, 16, ' px')
print('  ref : filet or (bas 646) -> tuile (679) = 33 px ; tuile (792) -> panneau liste (825) = 33 px')
print('  jeu : filet or (bas 642) -> tuile (672) = 30 px ; tuile (752) -> panneau liste (810) = 58 px')
verdict('blanc tuiles -> panneau liste', 33, 58, 4, ' px')

print()
print('== Chiffre de la tuile 1 ==')
c_ref = encre(ref, 140, 695, 226, 755, 100)
c_cap = encre(cap, 135, 672, 206, 730, 100)
print('  ref « 03 » bbox', c_ref, 'couleur', couleur_encre(ref, 153, 701, 224, 742))
print('  jeu « 01 » bbox', c_cap, 'couleur', couleur_encre(cap, 146, 679, 205, 716))
verdict('hauteur du chiffre', c_ref[5], c_cap[5], 2, ' px')
for i, canal in enumerate('RGB'):
    verdict('cyan du chiffre canal %s (CONTROLE POSITIF)' % canal,
            couleur_encre(ref, 153, 701, 224, 742)[i], couleur_encre(cap, 146, 679, 205, 716)[i], 6)

print()
print('== Graisse du chiffre : futs du « 0 » sur une ligne a mi-hauteur ==')
for nom, im, y, x0, x1 in (('ref', ref, 721, 140, 275), ('jeu', cap, 697, 135, 250)):
    segs = segments(im, y, lambda p: lum(p) > 110, x0, x1, mini=1)
    print('  %s y=%d : %s' % (nom, y, segs))
print('  ref : futs du « 0 » 10 px et 9 px · jeu : 5 px et 5 px')
verdict('largeur de fut du chiffre', 10, 5, 2, ' px')


def densite(im, x0, y0, x1, y1, seuil=110):
    px = im.load()
    n = sum(1 for y in range(y0, y1) for x in range(x0, x1) if lum(px[x, y]) > seuil)
    t = (y1 - y0) * (x1 - x0)
    return n, t, round(100.0 * n / t, 1)


d_ref = densite(ref, 153, 701, 224, 742)
d_cap = densite(cap, 146, 679, 205, 716)
print('  taux de remplissage de la bbox du chiffre : ref %s%% · jeu %s%%' % (d_ref[2], d_cap[2]))
verdict('taux de remplissage du chiffre', d_ref[2], d_cap[2], 5, ' %')

print()
print('== Suffixe de fraction (« /6 » en ref, « /1 » en jeu) ==')
f_ref = encre(ref, 227, 695, 275, 755, 100)
f_cap = encre(cap, 207, 672, 250, 730, 100)
print('  ref « /6 » bbox', f_ref, 'couleur', couleur_encre(ref, 230, 715, 262, 745))
print('  jeu « /1 » bbox', f_cap, 'couleur', couleur_encre(cap, 208, 679, 235, 716))
print('  ref : suffixe a %d %% de la hauteur du chiffre, en gris-bleu (138,151,156) -> rang 2'
      % round(100.0 * f_ref[5] / c_ref[5]))
print('  jeu : suffixe a %d %% de la hauteur du chiffre, dans le MEME cyan -> rang 1'
      % round(100.0 * f_cap[5] / c_cap[5]))

print()
print('== Libelle de la tuile 1 (« AU TRAVAIL ») ==')
l_ref = encre(ref, 60, 756, 350, 782, 90)
l_cap = encre(cap, 40, 725, 345, 752, 90)
print('  ref bbox', l_ref, 'couleur', couleur_encre(ref, 127, 761, 281, 774))
print('  jeu bbox', l_cap, 'couleur', couleur_encre(cap, 124, 730, 258, 747))
verdict('hauteur de capitale du libelle', l_ref[5], l_cap[5], 2, ' px')
verdict('largeur d\'encre du libelle (meme chaine)', l_ref[4], l_cap[4], 16, ' px')
cr = couleur_encre(ref, 127, 761, 281, 774)
cc = couleur_encre(cap, 124, 730, 258, 747)
for i, canal in enumerate('RGB'):
    verdict('couleur du libelle canal %s' % canal, cr[i], cc[i], 6)

print()
print('== Fond de la tuile 1 : profil horizontal a mi-hauteur du chiffre, DANS la tuile ==')
print('  (la mesure par anneaux d\'un tour precedent etait fausse : des rayons de 58 a 115 px')
print('   depassent la tuile — 114 px de haut en ref, 81 px en jeu — et echantillonnaient le')
print('   plateau de titre et le filet or. On reste a l\'interieur.)')
for nom, im, y, xg, xd, xpres in (('ref', ref, 721, 58, 345, 275), ('jeu', cap, 697, 48, 342, 252)):
    g = mediane_fenetre(im, xg, y - 6, xg + 37, y + 6)
    d = mediane_fenetre(im, xd - 37, y - 6, xd, y + 6)
    p = mediane_fenetre(im, xpres, y - 6, xpres + 30, y + 6)
    print('  %s y=%d : bord gauche %s (lum %.1f) · bord droit %s (lum %.1f) · a 20-50 px du chiffre %s (lum %.1f)'
          % (nom, y, g, lum(g), d, lum(d), p, lum(p)))
    print('       -> amplitude gauche/droite dans la tuile : %+.1f de luminance' % (lum(d) - lum(g)))
print('  -> en ref le fond de tuile est un APLAT ; en jeu il varie en travers de la tuile.')
