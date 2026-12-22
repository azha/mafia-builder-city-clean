"""07 — Détails : boîte de la carte, étiquette d'état, puce de condition, sous-chiffre « /n »,
voile interne de la liste, contrastes WCAG.
Contrôle positif : sur la RÉFÉRENCE, l'étiquette « VU » doit rendre #8a979c et la puce #d9ab4e
(jetons CSS) ; le contraste du titre de carte sur son fond doit dépasser 4,5:1 des deux côtés.
Contrôle négatif : le contraste de la clé `capability.*` (#7a838d sur #111823) est volontairement
BAS dans la maquette (≈3,4:1) — si l'instrument le donne haut, il ne mesure pas un contraste.
"""
import sys, os, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def mode_bbox(im, x0, y0, x1, y1, fond, tol=34):
    px = im.load(); c = collections.Counter(); pts = []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            p = px[x, y]
            if sum(abs(p[k] - fond[k]) for k in range(3)) > tol:
                c[p] += 1; pts.append((x, y))
    if not pts: return None
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return c.most_common(1)[0][0], (min(xs), min(ys), max(xs), max(ys)), len(pts)

def dire(n, r, L):
    if not r: print('   %-26s (rien)' % n); return
    m, b, k = r
    print('   %-26s encre=%s bbox=%s  %dx%d px (%.2f %%L de haut)  n=%d'
          % (n, hexa(m), b, b[2] - b[0] + 1, b[3] - b[1] + 1, 100.0 * (b[3] - b[1] + 1) / L, k))

print('== 07 détails ==')
ref = ouvrir('REF113'); j03 = ouvrir('J03_2400'); j05 = ouvrir('J05_2400')
FR = dehex('111823'); FJ = dehex('0d1622')

print('\nBOÎTE DE CARTE — montants verticaux (liseré #2a3648)')
def montants(im, y0, y1, nom):
    px = im.load(); out = []
    for x in range(30, 1050):
        n = sum(1 for y in range(y0, y1) if proche(px[x, y], dehex('2a3648'), 30))
        if n > .70 * (y1 - y0): out.append(x)
    print('   %-12s colonnes de liseré : %s' % (nom, out))
    return out
mr = montants(ref, 1085, 1280, 'RÉF carte2')
mj = montants(j03, 985, 1135, 'J03 carte')
print('   RÉF largeur de carte = %d px (%.2f %%L) ; J03 = %d px (%.2f %%L)'
      % (mr[-1] - mr[0] + 1, 100.0 * (mr[-1] - mr[0] + 1) / 1038,
         mj[-1] - mj[0] + 1, 100.0 * (mj[-1] - mj[0] + 1) / 1044))

print('\nÉTIQUETTE D\'ÉTAT « VU »')
dire('RÉF #113 (carte 2)', mode_bbox(ref, 900, 1092, 1005, 1132, FR), 1038)
dire('J03', mode_bbox(j03, 900, 998, 1008, 1040, FJ), 1044)
print('\nPUCE DE CONDITION (· tenue)')
dire('RÉF #113 (carte 2, l.1)', mode_bbox(ref, 118, 1190, 148, 1225, FR, 24), 1038)
dire('J03', mode_bbox(j03, 104, 1086, 138, 1120, FJ, 24), 1044)
print('\nSOUS-CHIFFRE « /n » du 1er compteur (jeton CSS #8a979c)')
dire('RÉF « /5 »', mode_bbox(ref, 212, 700, 262, 745, dehex('0f181f'), 40), 1038)
dire('J03 « /1 »', mode_bbox(j03, 214, 812, 258, 856, dehex('0d0d16'), 40), 1044)

print('\nVOILE INTERNE DE LA LISTE (.elast : box-shadow inset 0 0 22px #00000099)')
for nom, im, xa, ya in (('RÉF', ref, 60, 833), ('J03', j03, 60, 958), ('J05', j05, 60, 958)):
    bord = mediane_fenetre(im, xa, ya, xa + 14, ya + 14)
    loin = mediane_fenetre(im, 520, ya + 150, 560, ya + 180) if nom != 'RÉF' else mediane_fenetre(im, 60, 1292, 74, 1300)
    print('   %-4s coin de la liste=%s   loin du bord=%s   Δ=%s'
          % (nom, hexa(bord), hexa(loin), tuple(loin[k] - bord[k] for k in range(3))))

print('\nCONTRASTES WCAG (encre mesurée sur fond mesuré)')
C = [('RÉF titre carte', dehex('eae0c8'), FR), ('J03 titre carte', dehex('eae0c8'), FJ),
     ('RÉF clé capability (contrôle négatif)', dehex('7a838d'), FR),
     ('RÉF libellé compteur', dehex('8a979c'), dehex('0f181f')),
     ('J03 libellé compteur', dehex('b9ad92'), dehex('0d0d16')),
     ('RÉF sous-titre enseigne', dehex('b9ad92'), dehex('0c121c')),
     ('J03 sous-titre enseigne', dehex('b9ad92'), dehex('0b111b')),
     ('RÉF condition', dehex('b9ad92'), FR), ('J03 condition', dehex('b9ad92'), FJ),
     ('J03 description de carte', dehex('b9ad92'), FJ),
     ('RÉF message .rien (#117, jeton)', dehex('7a838d'), dehex('0d0f10')),
     ('J05 message .rien', dehex('7a838d'), dehex('0d0d0d')),
     ('J03 « Plus tard »', dehex('b9ad92'), dehex('0b0e14')),
     ('J03 CTA « La prendre »', dehex('f2c96a'), dehex('16161c')),
     ('J05 surtitre pann', dehex('b9ad92'), FJ),
     ('J05 bloc Palier', dehex('b9ad92'), FJ)]
for n, a, b in C:
    print('   %-40s %s sur %s = %.2f:1   %s' % (n, hexa(a), hexa(b), contraste(a, b),
          'OK ≥4,5' if contraste(a, b) >= 4.5 else ('≥3 seulement' if contraste(a, b) >= 3 else '⛔ <3')))
