"""06 — Échelles de texte : ligne à ligne. Deux grandeurs par ligne :
  - bande d'encre (ascendante→descendante) ;
  - HAUTEUR DE CAPITALE : hauteur d'encre de la colonne de la 1ʳᵉ capitale (fenêtre x la plus à
    gauche contenant de l'encre, hors ponctuation), ce que l'œil lit.
Ratios internes à une même image (titre .pann ÷ titre de carte) : comparables à la CSS de la
maquette (13px ÷ 9.4px = 1,383) sans dépendre de l'échelle ni du rendu.
Contrôle positif : sur la RÉFÉRENCE, ce même ratio doit retomber sur 1,38 (±0,06) — la mesure
reproduit un rapport connu de la feuille de style. Le témoin ici est le cadre #115 (cartes + pann),
dont l'image n'est PAS fournie : le contrôle se fait donc sur les deux tailles présentes dans #113
(titre de carte 9.4px ÷ clé 5.8px = 1,621).
"""
import sys, os, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def bandes(im, x0, y0, x1, y1, fond, tol=34, creux=4):
    px = im.load(); out = []; cur = None; vide = 0
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0, x1 + 1) if sum(abs(px[x, y][k] - fond[k]) for k in range(3)) > tol)
        if n:
            cur = [y, y] if cur is None else [cur[0], y]; vide = 0
        elif cur:
            vide += 1
            if vide > creux: out.append(tuple(cur)); cur = None
    if cur: out.append(tuple(cur))
    res = []
    for a, b in out:
        cols = {}
        for y in range(a, b + 1):
            for x in range(x0, x1 + 1):
                if sum(abs(px[x, y][k] - fond[k]) for k in range(3)) > tol:
                    cols.setdefault(x, []).append(y)
        if not cols: continue
        xs = sorted(cols)
        # 1ʳᵉ capitale : les 14 premières colonnes d'encre contiguës
        prem = [x for x in xs if x <= xs[0] + 13]
        ys = [y for x in prem for y in cols[x]]
        res.append(dict(y0=a, y1=b, h=b - a + 1, x0=xs[0], x1=xs[-1],
                        cap=max(ys) - min(ys) + 1, capy=(min(ys), max(ys))))
    return res

def montrer(nom, im, box, fond, tol=34):
    print('  %s  (fond=%s)' % (nom, hexa(fond)))
    for b in bandes(im, box[0], box[1], box[2], box[3], fond, tol):
        print('      bande y %4d..%-4d h=%3d | 1ʳᵉ capitale h=%3d (y %d..%d) | x %4d..%-4d'
              % (b['y0'], b['y1'], b['h'], b['cap'], b['capy'][0], b['capy'][1], b['x0'], b['x1']))

print('== 06 échelles de texte ==')
ref = ouvrir('REF113'); j03 = ouvrir('J03_2400'); j05 = ouvrir('J05_2400')
F_CT_REF = dehex('111823'); F_CT = dehex('0d1622'); F_PANN = dehex('0d1622')

print('\n[RÉF #113] carte 2 — titre « La séquence nommée » puis clé')
montrer('carte2', ref, (110, 1095, 760, 1180), F_CT_REF)
print('[RÉF #113] carte 2 — étiquette VU (coin haut-droit) et coût')
montrer('etiq+cout', ref, (820, 1090, 1000, 1170), F_CT_REF)
print('[RÉF #113] CTA « PRENDRE — 3 JETONS »')
montrer('cta', ref, (60, 1910, 1020, 1992), dehex('16191b'))

print('\n[J03] carte — titre, description, condition')
montrer('carte', j03, (105, 990, 900, 1125), F_CT)
print('[J03] étiquette VU')
montrer('etiq', j03, (900, 995, 1010, 1060), F_CT)
print('[J03] .pann — titre + corps')
montrer('pann', j03, (85, 1645, 1010, 1830), F_PANN)
print('[J03] CTA « La prendre » puis « Plus tard »')
montrer('cta', j03, (60, 1928, 1020, 2000), dehex('16161c'))
montrer('geste2', j03, (60, 2020, 1020, 2100), dehex('0b0e14'), 30)

print('\n[J05] .pann — surtitre + titre + corps')
montrer('pann', j05, (85, 1830, 1010, 2075), F_PANN)
print('[J05] message .rien et bloc Palier')
montrer('rien', j05, (200, 1140, 900, 1260), dehex('0d0d0d'), 30)
montrer('palier', j05, (100, 1280, 1000, 1570), F_PANN)

print('\nCONTRÔLE POSITIF (réf #113) : titre de carte ÷ clé doit valoir 9.4/5.8 = 1,621')
