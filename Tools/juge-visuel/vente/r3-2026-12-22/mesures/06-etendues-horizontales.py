# 06 — Etendues horizontales des zones citees dans les annexes du rapport :
# plateau de titre, panneau de liste, carte de dealer, pastilles de la barre d'onglets,
# et centres horizontaux.
# Controle POSITIF : centre horizontal du panneau cercle d'or (repere).
# Controle NEGATIF : centre horizontal du titre (connu decale en ref).
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

r107, r171, cap = ouvrir(REF107, REF171, CAP)
print()


def bords_verticaux(im, y, x0=0, x1=1080):
    """Segments de bord fin (42,54,72) sur la ligne y -> bords gauche/droit d'une boite."""
    return segments(im, y, est_bord, x0, x1, mini=2)


print('== Etendue horizontale des zones (bords fins sur une ligne interieure) ==')
cas = [
    ('ref107 plateau de titre', r107, 500, (21, 1058)),
    ('jeu    plateau de titre', cap, 560, (18, 1061)),
    ('ref107 panneau de liste', r107, 1750, (21, 1058)),
    ('jeu    panneau de liste', cap, 1900, (18, 1061)),
    ('ref171 carte de dealer ', r171, 880, (21, 1058)),
    ('jeu    carte de dealer ', cap, 1000, (18, 1061)),
]
for nom, im, y, pan in cas:
    segs = bords_verticaux(im, y)
    panlarg = pan[1] - pan[0] + 1
    print('  %-24s y=%4d : segments de bord %s' % (nom, y, segs))
    if 'carte' in nom and len(segs) == 4:          # liste (ext.) PUIS carte (int.)
        g, d = segs[1][0], segs[2][1]
    else:
        g, d = segs[0][0], segs[-1][1]
    larg = d - g + 1
    print('  %-24s          -> x %4d..%4d  largeur %4d px = %.1f %% du panneau (%d px) · centre %.1f'
          % ('', g, d, larg, 100.0 * larg / panlarg, panlarg, (g + d) / 2.0))
    print('  %-24s          -> marge au cadre or : gauche %d px · droite %d px'
          % ('', g - pan[0], pan[1] - d))

print()
print('== Centres horizontaux ==')
print('  panneau cercle d\'or : ref (21+1058)/2 = %.1f · jeu (18+1061)/2 = %.1f'
      % ((21 + 1058) / 2.0, (18 + 1061) / 2.0))
verdict('centre du panneau (CONTROLE POSITIF)', (21 + 1058) / 2.0, (18 + 1061) / 2.0, 16, ' px')
t_ref = encre(r107, 60, 500, 1020, 570)
t_cap = encre(cap, 60, 530, 1020, 600)
print('  titre : ref centre %.1f · jeu centre %.1f'
      % ((t_ref[0] + t_ref[2]) / 2.0, (t_cap[0] + t_cap[2]) / 2.0))
verdict('centre du titre (CONTROLE NEGATIF : la ref est decalee)',
        (t_ref[0] + t_ref[2]) / 2.0, (t_cap[0] + t_cap[2]) / 2.0, 2, ' px')
print('  jauge ronde : ref centre %.1f · jeu centre %.1f' % ((443 + 636) / 2.0, (448 + 631) / 2.0))
verdict('centre de la jauge ronde', (443 + 636) / 2.0, (448 + 631) / 2.0, 16, ' px')

print()
print('== Barre d\'onglets du jeu : pastilles rondes ==')
px = cap.load()
# le cercle est un liseré gris-bleu sur fond sombre : on cherche ses bornes verticales
col = [y for y in range(2130, 2320) if lum(px[256, y]) > 18]
print('  colonne x=256 (1re pastille) : encre faible de y=%s a y=%s' % (min(col), max(col)))
print('  ligne y=2243 : liseres de pastille aux x %s'
      % (segments(cap, 2243, lambda p: lum(p) > 26, 100, 1000, mini=2),))
print('  interieur des pastilles (mediane d\'une fenetre centrale) :',
      mediane_fenetre(cap, 240, 2230, 275, 2260))
print('  fond juste a cote                                        :',
      mediane_fenetre(cap, 150, 2230, 185, 2260))
print('  -> aucune icone : l\'interieur de la pastille et le fond voisin different de %.1f de luminance'
      % abs(lum(mediane_fenetre(cap, 240, 2230, 275, 2260)) - lum(mediane_fenetre(cap, 150, 2230, 185, 2260))))
print('  (rappel : la reference s\'arrete a y=2102, la barre n\'a pas d\'homologue — non jugeable)')
