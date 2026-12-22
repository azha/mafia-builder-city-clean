"""10 — Couche globale, sur le CROP DU PANNEAU seul (hors bandeau, hors dock).
Avertissement porté dans le rapport : la densité oppose 4 cartes (réf) à 1 carte (jeu) ; elle n'est
donc PAS un écart, seulement un repère. Palette : quantification à 12 couleurs.
Contrôle positif : la couleur dominante des deux crops doit être le fond de panneau (sombre,
luminance < 0,02) et peser > 40 % — si la dominante est claire, le crop est faux.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *
from PIL import Image

ZONES = {'REF113': (21, 452, 1058, 2078), 'J03_2400': (18, 522, 1061, 2222), 'J05_2400': (18, 522, 1061, 2222)}

for cle, z in ZONES.items():
    im = ouvrir(cle).crop(z)
    print('   crop %s  %s' % (z, im.size))
    q = im.quantize(colors=12, method=Image.MEDIANCUT).convert('RGB')
    cols = sorted(q.getcolors(100000), reverse=True)
    tot = im.size[0] * im.size[1]
    print('   palette (12) :')
    for n, c in cols[:6]:
        print('      %-9s %6.2f %%  L=%.4f' % (hexa(c), 100.0 * n / tot, lum(c)))
    pet = im.resize((im.size[0] // 4, im.size[1] // 4))
    px = pet.load()
    ls = [lum(px[x, y]) for y in range(pet.size[1]) for x in range(pet.size[0])]
    ls.sort()
    encre = sum(1 for v in ls if v > .035) / len(ls)
    print('   luminance moyenne = %.4f  médiane = %.4f  part « encre » (L>0,035) = %.1f %%\n'
          % (sum(ls) / len(ls), ls[len(ls) // 2], 100 * encre))
