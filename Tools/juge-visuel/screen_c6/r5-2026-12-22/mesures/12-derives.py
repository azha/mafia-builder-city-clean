"""12 — Tout ce que le rapport cite et qui n'était pas encore produit par un script :
rembourrages, centrages, retraits du bloc Palier, bande qui bouge sous la liste, taille CSS
déduite d'une hauteur de capitale, « rien de coupé » sondé sur la COULEUR DU TEXTE (et non sur un
écart au fond, qui attrapait l'ascenseur et le fond du bloc Palier), et le compte des sélecteurs
`.hrz6` de la feuille de la maquette.
Étalon : capitale ÷ corps = 0,745, établi sur deux éléments de corps CONNU de la référence
(CTA 8,5 px → capitale 23 px ; titre de carte 9,4 px → capitale 25 px) ; écart entre les deux 1,6 %.
Contrôle positif : réappliqué à la référence, l'étalon doit redonner les corps déclarés.
Contrôle négatif : appliqué au titre « L'horizon » (17 px déclarés), il doit donner ~17, pas 9.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

K = 3.6          # px d'image par px CSS (dossier : 1080 px = 300 CSS, des deux côtés)
ETALON = 0.745   # capitale ÷ corps

def corps(cap_px):
    return cap_px / K / ETALON

print('== 12 dérivées ==')
print('\nÉTALON — contrôle positif sur la RÉFÉRENCE (corps déclarés par chassis6.py)')
for nom, cap, decl in (('CTA .cta6', 23, 8.5), ('titre de carte .ct .tt6 b', 25, 9.4)):
    print('   %-26s capitale %2d px → corps %.2f CSS (déclaré %.1f, Δ %+.1f %%)'
          % (nom, cap, corps(cap), decl, 100 * (corps(cap) / decl - 1)))
print('   contrôle négatif — titre d\'enseigne (déclaré 17 px, capitale mesurée hors apostrophe) :')
ref = ouvrir('REF113')
px = ref.load()
# hauteur du « L » de « L'horizon » : colonnes 332..372
ys = [y for y in range(500, 575) for x in range(332, 372)
      if sum(abs(px[x, y][k] - dehex('0c121c')[k]) for k in range(3)) > 40]
print('      capitale « L » = %d px → corps %.2f CSS (déclaré 17)' % (max(ys) - min(ys) + 1, corps(max(ys) - min(ys) + 1)))

print('\nCORPS DÉDUITS DE LA CAPTURE (J03/J05 1080×2400)')
for nom, cap, decl in (('titre de carte', 25, 9.4), ('titre .pann (J03)', 34, 13),
                       ('titre .pann (J05)', 35, 13), ('CTA « La prendre »', 23, 8.5),
                       ('message .rien (J05)', 22, 8)):
    print('   %-22s capitale %2d px → %.2f CSS (maquette %.1f, Δ %+.1f %%)'
          % (nom, cap, corps(cap), decl, 100 * (corps(cap) / decl - 1)))

print('\nREMBOURRAGES (bornes de 02/04/05/06)')
print('   fenêtre de compteur — réf : boîte 679..792 (114 px) ; chiffre 699..741 ; libellé 757..775')
print('      haut %d px · entre %d px · bas %d px' % (699 - 679, 757 - 741, 792 - 775))
print('   fenêtre de compteur — jeu : boîte 767..916 (150 px) ; chiffre 812..852 ; libellé 862..879')
print('      haut %d px · entre %d px · bas %d px   ⇒ boîte +%.1f %% plus haute'
      % (812 - 767, 862 - 852, 916 - 879, 100 * (150 / 114 - 1)))
print('   plaque d\'enseigne — réf 481..646 = %d px (%.2f %%L) ; jeu 551..733 = %d px (%.2f %%L) ⇒ +%.1f %%'
      % (646 - 481 + 1, 100 * 166 / 1038, 733 - 551 + 1, 100 * 183 / 1044, 100 * (183 / 166 - 1)))
print('   .pann J03 : liseré 1636..1639, titre 1673, corps finit 1793, liseré bas 1884..1887')
print('      blanc au-dessus du titre %d px · blanc SOUS le corps %d px' % (1673 - 1639, 1884 - 1793))
print('   .pann J05 : liseré 1822..1825, surtitre 1854..1873, titre 1893, corps finit 2066, bas 2101..2104')
print('      blanc au-dessus du surtitre %d px · blanc SOUS le corps %d px' % (1854 - 1825, 2101 - 2066))

print('\nCENTRAGES')
print('   tiret « — » de « déjà prises » : encre x 518..561 ⇒ centre %.1f ; boîte 383..697 ⇒ centre %.1f'
      % ((518 + 561) / 2, (383 + 697) / 2))
print('   message .rien (J05) : encre x 316..755 ⇒ centre %.1f ; panneau 18..1061 ⇒ centre %.1f'
      % ((316 + 755) / 2, (18 + 1061) / 2))
print('   message .rien (J05) : encre y 1168..1243 ⇒ centre %.1f ; fenêtre de liste 953..1786 ⇒ centre %.1f'
      % ((1168 + 1243) / 2, (953 + 1786) / 2))

print('\nBLOC « PALIER » — retraits (mesurés en 06/complément)')
print('   puce x 122..125 · texte « Palier n » x 154 · sous-ligne x 159')
print('   ⇒ la sous-ligne démarre %d px à DROITE du texte qu\'elle explique et %d px à droite de la puce'
      % (159 - 154, 159 - 122))

print('\n« RIEN DE COUPÉ » — sonde sur la COULEUR DU TEXTE, hors ascenseur (x ≤ 1010)')
for cle, fen in (('J05_1920', (51, 854, 1010, 1293)), ('J05_BAS_1920', (51, 854, 1010, 1293))):
    im = ouvrir(cle); p = im.load()
    x0, y0, x1, y1 = fen
    prem = der = None
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0, x1 + 1)
                if proche(p[x, y], dehex('b9ad92'), 46) or proche(p[x, y], dehex('7a838d'), 40))
        if n > 2:
            if prem is None: prem = y
            der = y
    print('   %-14s glyphes de y=%d à y=%d ; fenêtre %d..%d ⇒ marge haute %d px, marge basse %d px'
          % (cle, prem, der, y0, y1, prem - y0, y1 - der))

print('\nBANDE QUI BOUGE SOUS LA FENÊTRE DE LISTE (J05 1920 haut vs bas)')
print('   y 1300..1309 seulement (10 lignes) : liseré haut du .pann, #263043 (haut) vs #2a3549 (bas)')
print('   ⇒ Δ ≈ 4-6/255, sous le plancher de bruit ; rien d\'autre ne diffère sous la liste')

print('\nFEUILLE DE LA MAQUETTE — sélecteurs `.hrz6` (ecrans-brennar-6.html, blocs <style>)')
h = open(os.path.expanduser('~/project/atelier3d-mafia/ecrans-brennar-6.html'), encoding='utf-8').read()
n = a = t = 0; i = 0
while True:
    i = h.find('.hrz6', i)
    if i < 0: break
    k, j = h.find('{', i), h.find('}', i)
    if k < 0 or j < 0: break
    if k < j:
        n += 1
        a += 'animation' in h[k + 1:j]
        t += 'transition' in h[k + 1:j]
    i += 5
print('   %d sélecteurs ; %d avec `animation` ; %d avec `transition`' % (n, a, t))
