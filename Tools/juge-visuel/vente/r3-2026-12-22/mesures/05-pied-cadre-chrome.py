# 05 — Pied du panneau (CTA + note), cadre or, bandeau haut, barre d'onglets.
# Controle POSITIF : couleur du filet or du cadre en HAUT du panneau.
# Controle NEGATIF : la meme couleur en BAS du panneau (attendue differente en jeu).
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

ref, cap = ouvrir(REF107, CAP)
print()

print('== Pied du panneau ==')
print('  ref107 colonne x=60 :', transitions(ref, 60, 1890, 2085, 10))
print('  ref107 bouton « AFFECTER UN DEALER » : bordure or 1902..1904 et 1993..1995 (94 px)')
print('         libelle, bbox encre :', encre(ref, 60, 1910, 1020, 1990, 90))
print('  ref107 note de pied, bbox encre      :', encre(ref, 60, 2000, 1020, 2070, 90))
print('         (« une caisse est deja en haut de l\'echelle — et rien ne la vide »)')
print()
print('  jeu : bas du panneau de liste 2122 · bas du cadre or 2381')
print('  jeu bande 2123..2205 (homologue du bouton), bbox encre :', encre(cap, 30, 2123, 1050, 2205, 90))
print('  jeu bande 2123..2300 (homologue bouton+note), bbox encre :', encre(cap, 30, 2123, 1050, 2300, 90))
print('  -> aucun pixel d\'encre : ni bouton, ni note de pied.')
print()
print('  La note de pied n\'existe QUE dans le cadre 107 :')
r171b, r109b = ouvrir(REF171, REF109)
for nom, im in (('ref107', ref), ('ref171', r171b), ('ref109', r109b)):
    print('    %s, encre en y 2000..2070 : %s' % (nom, encre(im, 60, 2000, 1020, 2070, 90)))
print('    ref171 : c\'est son BOUTON (960x47, plein cadre), pas une note ; ref109 : la queue de')
print('    « RAMASSER — IMPOSSIBLE » (511x8). Seul 107 porte un texte libre de 713x24.')
print('    Et ce texte parle d\'une caisse PLEINE (« deja en haut de l\'echelle ») : le cadre 107')
print('    affiche « 01 CAISSES PLEINES », la capture « 00 ». La note est conditionnee par les')
print('    valeurs, qui ne sont pas celles de la maquette -> NON VERIFIE, pas un ecart de forme.')
segs = segments(cap, 2160, est_or, mini=2)
print('  jeu : or present a y=2160 ->', segs, '(montants du cadre seulement)')

print()
print('== Cadre or : degrade vertical ==')
print('  ref107 montant gauche (x 21..23) :')
for y in (460, 900, 1400, 1800, 2060):
    print('     y=%4d  %s' % (y, mediane_fenetre(ref, 21, y, 24, y + 2)))
print('  jeu montant gauche (x 18..21) :')
for y in (530, 900, 1400, 1800, 2100, 2200, 2300, 2370):
    print('     y=%4d  %s' % (y, mediane_fenetre(cap, 18, y, 22, y + 2)))
print('  ref107 ligne basse du cadre y=2077 :', mediane_fenetre(ref, 100, 2076, 900, 2079))
print('  jeu    ligne basse du cadre y=2380 :', mediane_fenetre(cap, 100, 2379, 900, 2382))
h_ref = mediane_fenetre(ref, 21, 460, 24, 462)
b_ref = mediane_fenetre(ref, 21, 2060, 24, 2062)
h_cap = mediane_fenetre(cap, 18, 530, 22, 532)
b_cap = mediane_fenetre(cap, 18, 2370, 22, 2372)
for i, canal in enumerate('RGB'):
    verdict('cadre en HAUT canal %s (CONTROLE POSITIF)' % canal, h_ref[i], h_cap[i], 6)
print('  ref : du haut au bas du cadre, ecart de luminance %+.1f' % (lum(b_ref) - lum(h_ref)))
print('  jeu : du haut au bas du cadre, ecart de luminance %+.1f' % (lum(b_cap) - lum(h_cap)))
verdict('luminance du cadre en bas (CONTROLE NEGATIF)', round(lum(b_ref), 1), round(lum(b_cap), 1), 6)

print()
print('== Bandeau haut (chrome partage) ==')
for nom, b in (('ref107 ARGENT', encre(ref, 30, 30, 330, 70, 90)),
               ('jeu    ARGENT', encre(cap, 30, 20, 330, 60, 90)),
               ('ref107 montant', encre(ref, 30, 70, 330, 135, 90)),
               ('jeu    montant', encre(cap, 30, 60, 330, 115, 90)),
               ('ref107 JOUR n', encre(ref, 750, 30, 1060, 70, 90)),
               ('jeu    JOUR n', encre(cap, 750, 20, 1060, 60, 90))):
    print('  %-15s bbox %s' % (nom, b))
print('  ref « ARGENT » : 6 signes sur 141 px = 23,5 px/signe (capitales espacees)')
print('  jeu « ARGENT » : 6 signes sur 107 px = 17,8 px/signe')
verdict('chasse de « ARGENT » (meme chaine)', 141, 107, 16, ' px')
print('  ref montant « 24 850 € » : hauteur de chiffre 41 px · jeu « 10 000 € » : 27 px')
verdict('hauteur de chiffre du montant', 41, 27, 2, ' px')

print()
print('== Elements du bandeau SANS homologue dans la reference ==')
xs = [x for x in range(1080) if est_or(cap.load()[x, 141])]
print('  jeu : filet or horizontal y=141..142, x %d..%d (%d px), couleur %s'
      % (min(xs), max(xs), len(xs), mediane_fenetre(cap, 200, 141, 400, 143)))
print('  ref : filet or dans tout le bandeau (y<452) ?',
      [y for y in range(0, 452)
       if sum(1 for x in range(0, 1080, 4) if est_or(ref.load()[x, y])) > 60] or 'AUCUN')
neutre = lambda p: lum(p) > 55 and max(p) - min(p) < 22


def couleur_des_pixels(im, x0, y0, x1, y1, pred):
    px = im.load()
    ps = [px[x, y] for y in range(y0, y1) for x in range(x0, x1) if pred(px[x, y])]
    if not ps:
        return None
    return tuple(sorted(c)[len(c) // 2] for c in zip(*ps))


print('  jeu : trait gris coude a gauche du montant, bbox', boite(cap, 0, 50, 100, 90, neutre),
      'couleur', couleur_des_pixels(cap, 0, 50, 100, 90, neutre))
print('  ref : meme bande (x 0..99, y 50..89),       bbox', boite(ref, 0, 50, 100, 90, neutre))
print('        -> en ref, les quelques px isoles sont la frange des glyphes ; en jeu,')
print('           264 px forment un trait plein qui chevauche le « 1 » du montant (encre des x=49).')
print('  jeu : losange or sous la jauge (y 219..260), bbox', boite(cap, 450, 219, 650, 260, est_or))
print('  ref : meme bande,                            bbox', boite(ref, 450, 219, 650, 260, est_or))
# le filet or du bandeau (y 141..142) traverse la jauge en jeu : on mesure le diametre
# sur la MOITIE HAUTE de chaque anneau, qui contient son point le plus large.
for nom, im in (('ref', ref), ('jeu', cap)):
    larg = []
    for y in range(10, 136):
        xs = [x for x in range(400, 680) if est_or(im.load()[x, y])]
        if xs:
            larg.append((max(xs) - min(xs) + 1, y, min(xs), max(xs)))
    larg.sort(reverse=True)
    print('  %s jauge : diametre exterieur de l\'anneau or = %d px (ligne la plus large y=%d, x %d..%d)'
          % (nom, larg[0][0], larg[0][1], larg[0][2], larg[0][3]))
verdict('diametre de la jauge', 194, 184, 16, ' px')

print()
print('== Barre d\'onglets (jeu) ==')
print('  jeu : libelles EMPIRE/FAMILLE/FILIERE/PLUS, bbox encre', encre(cap, 30, 2300, 1050, 2360, 90))
print('  ref : l\'image de reference s\'arrete a y=2102 et le cadre or s\'y ferme a y=2076..2078 ;')
print('        ce qui suit (y 2095..2101, premiere bande claire) est COUPE :',
      mediane_fenetre(ref, 100, 2096, 900, 2099))
print('  -> la barre d\'onglets n\'a PAS d\'homologue visible : non jugeable dans ce dossier.')

print()
print('== Fond du panneau de liste (mediane de fenetre, zone vide des deux cotes) ==')
print('  ref107 (x 60..300, y 1700..1800, sous la 6e carte qui finit a 1629) :',
      mediane_fenetre(ref, 60, 1700, 300, 1800))
print('  jeu    (x 60..300, y 1700..1800, sous la carte unique qui finit a 1273) :',
      mediane_fenetre(cap, 60, 1700, 300, 1800))
fr = mediane_fenetre(ref, 60, 1700, 300, 1800)
fj = mediane_fenetre(cap, 60, 1700, 300, 1800)
for i, canal in enumerate('RGB'):
    verdict('fond du panneau de liste canal %s' % canal, fr[i], fj[i], 6)
print('  (une lecture d\'UN pixel a x=60 avait donne (7,8,9) contre (13,13,13) : la mediane de')
print('   fenetre, elle, les rend egaux. L\'ecart etait celui de l\'instrument, pas de l\'ecran.)')

print()
print('== Couche globale ==')
for nom, im, y0, y1 in (('ref107', ref, 0, 2102), ('jeu', cap, 0, 2400)):
    pet = im.resize((135, (y1 - y0) // 16))
    q = pet.quantize(colors=6, method=2).convert('RGB')
    cs = sorted(q.getcolors(), reverse=True)
    tot = sum(c for c, _ in cs)
    print('  %s palette dominante :' % nom,
          ', '.join('%s %.1f%%' % (v, 100.0 * c / tot) for c, v in cs))
    px = pet.load()
    L = [lum(px[x, y]) for y in range(pet.size[1]) for x in range(pet.size[0])]
    print('       luminance moyenne %.1f · part d\'« encre » (lum>60) %.1f %%'
          % (sum(L) / len(L), 100.0 * sum(1 for v in L if v > 60) / len(L)))
