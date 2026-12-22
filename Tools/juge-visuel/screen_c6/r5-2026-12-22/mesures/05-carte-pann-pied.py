"""05 — Carte, panneau d'explication (.pann), pied. Aplats par MÉDIANE d'une fenêtre à ≥6 px de
tout bord ; encre par MODE des pixels qui s'écartent du fond mesuré.
Témoin : la carte de la référence comparée est la 2ᵉ (« La séquence nommée », étiquette VU,
2 conditions tenues) — même ÉTAT que la carte en jeu (étiquette VU) ; la 1ʳᵉ est « neuf ».
Contrôle positif : fond et liseré de cette carte de référence = jetons CSS #111823 et #2a3648.
Contrôle négatif : la couleur de la puce de condition (#d9ab4e) doit, elle, être LOIN du texte.
"""
import sys, os, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def mode_encre(im, x0, y0, x1, y1, fond, tol=40):
    px = im.load(); c = collections.Counter(); pts = []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            p = px[x, y]
            if sum(abs(p[k] - fond[k]) for k in range(3)) > tol:
                c[p] += 1; pts.append((x, y))
    if not pts: return None
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return c.most_common(1)[0][0], (min(xs), min(ys), max(xs), max(ys)), len(pts)

def dire(nom, im, zone, fond, L):
    r = mode_encre(im, *zone, fond)
    if not r: print('      %-22s (rien)' % nom); return
    m, bb, n = r
    print('      %-22s encre=%s bbox=%s h=%d px (%.2f %%L) larg=%d n=%d'
          % (nom, hexa(m), bb, bb[3] - bb[1] + 1, 100.0 * (bb[3] - bb[1] + 1) / L, bb[2] - bb[0] + 1, n))

print('== 05 carte / pann / pied ==')
ref = ouvrir('REF113'); j03 = ouvrir('J03_2400'); j05 = ouvrir('J05_2400')

print('\nRÉFÉRENCE — .elast (fond) et carte 2 « La séquence nommée » (y 1078..1285)')
f_el = mediane_fenetre(ref, 60, 836, 90, 850)
print('   .elast fond médian = %s   (jeton CSS #0d0f10)' % hexa(f_el))
f_ct = mediane_fenetre(ref, 200, 1180, 260, 1195)
print('   .ct fond médian = %s   liseré = %s   (jetons #111823 / #2a3648)'
      % (hexa(f_ct), hexa(mediane_fenetre(ref, 80, 1150, 82, 1170))))
dire('titre carte', ref, (110, 1095, 700, 1145), f_ct, 1038)
dire('clé capability', ref, (110, 1148, 700, 1180), f_ct, 1038)
dire('étiquette VU', ref, (880, 1095, 1000, 1125), f_ct, 1038)
dire('condition 1 (texte)', ref, (140, 1188, 800, 1222), f_ct, 1038)
dire('puce condition 1', ref, (116, 1188, 136, 1222), f_ct, 1038)

print('\nJ03 — .elast et la carte (y 979..1139)')
f_el3 = mediane_fenetre(j03, 60, 958, 90, 972)
print('   .elast fond médian = %s' % hexa(f_el3))
f_c3 = mediane_fenetre(j03, 200, 1100, 260, 1115)
print('   carte fond médian = %s   liseré = %s' % (hexa(f_c3), hexa(mediane_fenetre(j03, 78, 1050, 80, 1080))))
dire('titre carte', j03, (105, 992, 850, 1040), f_c3, 1044)
dire('description', j03, (105, 1043, 950, 1078), f_c3, 1044)
dire('condition 1 (texte)', j03, (140, 1082, 900, 1120), f_c3, 1044)
dire('puce condition 1', j03, (108, 1082, 134, 1120), f_c3, 1044)
dire('étiquette VU', j03, (900, 992, 1000, 1030), f_c3, 1044)

print('\nJ03 — .pann (y 1636..1887)')
f_p3 = mediane_fenetre(j03, 700, 1850, 900, 1875)
print('   .pann fond médian = %s   (jeton #111823)' % hexa(f_p3))
dire('titre pann', j03, (85, 1645, 1010, 1745), f_p3, 1044)
dire('corps pann', j03, (85, 1748, 1010, 1830), f_p3, 1044)
print('\nJ03 — pied : CTA (y 1920..2005) puis geste secondaire')
f_cta = mediane_fenetre(j03, 200, 1950, 300, 1975)
print('   fond CTA médian = %s  (jeton #16191b)  liseré or = %s  (jeton #b08d3e)'
      % (hexa(f_cta), hexa(mediane_fenetre(j03, 300, 1921, 400, 1922))))
dire('libellé CTA', j03, (60, 1930, 1020, 1998), f_cta, 1044)
f_b = mediane_fenetre(j03, 200, 2030, 300, 2050)
dire('geste secondaire', j03, (60, 2020, 1020, 2110), f_b, 1044)

print('\nRÉFÉRENCE — pied : CTA (y 1902..1995) et note')
f_ctar = mediane_fenetre(ref, 200, 1930, 300, 1955)
print('   fond CTA médian = %s  liseré or = %s' % (hexa(f_ctar), hexa(mediane_fenetre(ref, 300, 1903, 400, 1904))))
dire('libellé CTA', ref, (60, 1912, 1020, 1988), f_ctar, 1038)
f_n = mediane_fenetre(ref, 200, 2020, 300, 2035)
dire('note', ref, (60, 2010, 1020, 2060), f_n, 1038)

print('\nJ05 — message .rien et bloc « Palier » (elast 950..1789)')
f_el5 = mediane_fenetre(j05, 60, 958, 90, 972)
print('   .elast fond médian = %s' % hexa(f_el5))
dire('message .rien', j05, (200, 1150, 880, 1260), f_el5, 1044)
print('   bloc Palier fond médian = %s' % hexa(mediane_fenetre(j05, 700, 1320, 900, 1350)))
dire('bloc Palier (encre)', j05, (90, 1270, 1010, 1580), mediane_fenetre(j05, 700, 1320, 900, 1350), 1044)
print('\nJ05 — .pann (y 1822..2104)')
f_p5 = mediane_fenetre(j05, 700, 2060, 900, 2085)
print('   .pann fond médian = %s' % hexa(f_p5))
dire('surtitre pann', j05, (85, 1830, 1010, 1880), f_p5, 1044)
dire('titre pann', j05, (85, 1882, 1010, 1990), f_p5, 1044)
dire('corps pann', j05, (85, 1992, 1010, 2070), f_p5, 1044)
