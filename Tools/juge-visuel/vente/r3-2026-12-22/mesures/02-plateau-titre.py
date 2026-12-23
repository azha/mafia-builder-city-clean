# 02 — Plateau de titre : titre, sous-titre, filet or.
# Controle POSITIF : hauteur de capitale du titre « La vente » et sa couleur.
# Controle NEGATIF : largeur d'encre du sous-titre (connue differente a l'oeil).
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

ref, cap = ouvrir(REF107, CAP)
print()

print('== Bornes verticales du plateau (colonne x=70, ruptures > 8) ==')
print('  ref :', transitions(ref, 70, 455, 700))
print('  jeu :', transitions(cap, 70, 525, 700))
print('  ref : bord haut de plaque 481..483 · filet or 640..646 (7 px) · plaque haute de 159 px')
print('  jeu : bord haut de plaque 532..535 · filet or 635..642 (8 px) · plaque haute de 103 px')
verdict('hauteur du plateau de titre', 159, 103, 16, ' px')
verdict('epaisseur du filet or', 7, 8, 2, ' px')

print()
print('== Profil de lignes : ou est l\'encre dans le plateau ==')
for nom, im, y0, y1 in (('ref', ref, 500, 650), ('jeu', cap, 530, 646)):
    px = im.load()
    bandes = []
    cur = None
    for y in range(y0, y1):
        n = sum(1 for x in range(60, 1020) if lum(px[x, y]) > 90)
        plein = n > 0
        if plein and cur is None:
            cur = y
        if not plein and cur is not None:
            bandes.append((cur, y - 1, y - cur))
            cur = None
    if cur is not None:
        bandes.append((cur, y1 - 1, y1 - cur))
    print('  %s bandes d\'encre (debut,fin,hauteur) : %s' % (nom, bandes))

print()
print('== Titre « La vente » ==')
t_ref = encre(ref, 60, 500, 1020, 570)
t_cap = encre(cap, 60, 530, 1020, 600)
print('  ref bbox', t_ref, 'couleur', couleur_encre(ref, 349, 515, 718, 560))
print('  jeu bbox', t_cap, 'couleur', couleur_encre(cap, 359, 545, 720, 590))
verdict('hauteur de capitale du titre (CONTROLE POSITIF)', t_ref[5], t_cap[5], 2, ' px')
verdict('largeur d\'encre du titre', t_ref[4], t_cap[4], 16, ' px')

print()
print('== Sous-titre « QUI VEND, ET CE QU\'IL Y A DANS LA CAISSE » ==')
s_ref = encre(ref, 60, 582, 1020, 615)
s_cap = encre(cap, 60, 610, 1020, 634)
print('  ref bbox', s_ref, 'couleur', couleur_encre(ref, 102, 589, 969, 606))
print('  jeu bbox', s_cap, 'couleur', couleur_encre(cap, 244, 616, 835, 633))
print('  ref : encre sur %d px = %.1f %% de la largeur du panneau (1038)' % (s_ref[4], 100.0 * s_ref[4] / 1038))
print('  jeu : encre sur %d px = %.1f %% de la largeur du panneau (1044)' % (s_cap[4], 100.0 * s_cap[4] / 1044))
verdict('largeur d\'encre du sous-titre (CONTROLE NEGATIF)', s_ref[4], s_cap[4], 16, ' px')

print()
print('== Graisse du sous-titre : largeur des futs sur une ligne a mi-hauteur ==')
for nom, im, y, x0, x1 in (('ref', ref, 597, 100, 500), ('jeu', cap, 625, 242, 560)):
    segs = segments(im, y, lambda p: lum(p) > 110, x0, x1, mini=1)
    larg = [s[2] for s in segs]
    larg_tri = sorted(larg)
    print('  %s y=%d : %d futs, largeurs %s, mediane %d px'
          % (nom, y, len(larg), larg[:12], larg_tri[len(larg_tri) // 2]))

print()
print('== COLLISION sous-titre / filet or ==')
# ligne de base = mediane, colonne par colonne, du plus bas pixel d'encre du sous-titre
blanc = {}
# ATTENTION : la fenetre doit DEPASSER le filet, sinon elle tronque la mesure et
# fabrique un blanc qui n'existe pas. On ne compte que l'encre NON-OR.
for nom, im, x0, x1, ytop, ybot, ruletop in (('ref', ref, 102, 969, 585, 639, 640),
                                             ('jeu', cap, 244, 835, 612, 645, 635)):
    px = im.load()
    bas = []
    for x in range(x0, x1):
        col = [y for y in range(ytop, ybot) if lum(px[x, y]) > 90 and not est_or(px[x, y])]
        if col:
            bas.append(max(col))
    bas.sort()
    ligne = bas[len(bas) // 2]
    blanc[nom] = ruletop - ligne
    print('  %s : ligne de base du sous-titre y=%d · encre non-or la plus basse y=%d · haut du filet y=%d'
          % (nom, ligne, max(bas), ruletop))
    print('       -> l\'encre descend %s le haut du filet'
          % ('de %d px SOUS' % (max(bas) - ruletop + 1) if max(bas) >= ruletop
             else 'jusqu\'a %d px AU-DESSUS de' % (ruletop - max(bas))))
    print('       -> blanc entre la ligne de base et le filet : %d px' % blanc[nom])
verdict('blanc ligne de base -> filet or', blanc['ref'], blanc['jeu'], 4, ' px')

print()
print('== Jambage du premier glyphe « Q » de « QUI » ==')
# Combien de px l'encre descend-elle SOUS la ligne de base, et que trouve-t-on juste dessous ?
for nom, im, qx0, qx1, ytop, base, ruletop in (('ref', ref, 102, 136, 585, 605, 640),
                                               ('jeu', cap, 244, 272, 612, 631, 635)):
    px = im.load()
    sous = [y for y in range(base + 1, ruletop + 14)
            for x in range(qx0, qx1) if lum(px[x, y]) > 90 and not est_or(px[x, y])]
    orpx = [y for y in range(base + 1, ruletop + 14)
            for x in range(qx0, qx1) if est_or(px[x, y])]
    print('  %s Q en x=%d..%d : encre non-or sous la ligne de base jusqu\'a y=%s (%d px) ;'
          % (nom, qx0, qx1 - 1, max(sous) if sous else '-', len(sous)))
    print('       or (filet) des y=%s  -> jambage %s'
          % (min(orpx) if orpx else '-',
             'DEGAGE' if (orpx and sous and min(orpx) - max(sous) > 6) else 'AVALE PAR LE FILET'))
