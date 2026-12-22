"""01 — Repères : le cerne d'or du panneau ㊱ dans la référence et dans chaque capture.
Méthode : les MONTANTS verticaux d'or (longues colonnes) donnent x0/x1 ; entre eux, les longues
lignes horizontales d'or donnent y0/y1. La barre du HUD (ligne d'or pleine largeur, y≈141) est
écartée parce qu'elle sort des montants.
Contrôle positif : la LARGEUR du cerne doit être identique (±6 px) entre référence et captures
(dossier : 1080 px = 300 CSS des deux côtés, rapport 1,00).
Contrôle négatif : la HAUTEUR du cerne doit DIFFÉRER (maquette height:462 CSS, client plein écran).
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

def est_or(p):
    r, g, b = p
    return r > 110 and b < 115 and r - b > 55 and 70 < g < 190

def cerne(im, nom):
    L, H = im.size
    px = im.load()
    montants = []
    for x in range(L):
        n = sum(1 for y in range(0, H, 2) if est_or(px[x, y]))
        if n * 2 > 380:                      # un montant du cerne court sur des centaines de px
            montants.append(x)
    g = [x for x in montants if x < L // 2]
    d = [x for x in montants if x >= L // 2]
    x0, x1 = (min(g), max(d)) if g and d else (None, None)
    dedans = range(x0 + 12, x1 - 11) if x0 is not None else range(L)
    rows = []
    for y in range(H):
        n = sum(1 for x in dedans if est_or(px[x, y]))
        if n > .80 * len(dedans):
            rows.append(y)
    y0, y1 = (min(rows), max(rows)) if rows else (None, None)
    print('  %-13s montants x=%s..%s (g=%s d=%s) ; traverses y=%s' % (nom, x0, x1, g, d, rows[:14]))
    return x0, y0, x1, y1

print('== 01 repères ==')
res = {}
for cle in ('REF113', 'J03_2400', 'J03_1920', 'J05_2400', 'J05_1920', 'J05_BAS_1920'):
    im = ouvrir(cle)
    b = cerne(im, cle)
    res[cle] = b
    print('  >> %-13s cerne = %s  largeur=%s hauteur=%s' % (cle, b, b[2] - b[0] + 1, b[3] - b[1] + 1))

lr = res['REF113'][2] - res['REF113'][0] + 1
hr = res['REF113'][3] - res['REF113'][1] + 1
print('\nCONTRÔLE POSITIF — largeur du cerne (attendu : égal)')
for k, b in res.items():
    print('   %-13s largeur=%4d  Δ=%+d px (%.1f %% de 1080)' % (k, b[2] - b[0] + 1, b[2] - b[0] + 1 - lr, 100.0 * (b[2] - b[0] + 1) / 1080))
print('CONTRÔLE NÉGATIF — hauteur du cerne (attendu : différent)')
for k, b in res.items():
    h = b[3] - b[1] + 1
    print('   %-13s hauteur=%4d  Δ=%+d px (%.3f× la réf)' % (k, h, h - hr, h / hr))
print('\nréférence : hauteur/largeur = %.3f (maquette : 462/300 CSS = %.3f)' % (hr / lr, 462 / 300))
for k, b in res.items():
    print('   %-13s h/l = %.3f' % (k, (b[3] - b[1] + 1) / (b[2] - b[0] + 1)))
