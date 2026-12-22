#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Textes : hauteur de capitale et couleur du titre .enseigne b, du sous-titre .enseigne i,
des titres de colonne .pi i, des libelles .pi b et des sous-lignes .pi .cle.
Couleur = mediane des pixels les plus encres du bloc (>=70 % de la luminance max du bloc),
pour ne pas echantillonner la frange d'anti-crenelage.
Controle positif : le token .enseigne b est #f2c96b (242,201,107) dans la CSS de la maquette.
Controle negatif : .pi i est #8a979c (138,151,156), nettement plus froid et plus sombre."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAP = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Pistes_1080x2400.png")


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


def bloc(px, x0, x1, y0, y1, seuil_rel=0.70):
    """bbox de l'encre + couleur mediane du coeur des glyphes."""
    pts = [(x, y, px[x, y]) for y in range(y0, y1) for x in range(x0, x1)]
    if not pts:
        return None
    lmax = max(lum(p[2]) for p in pts)
    lmin = min(lum(p[2]) for p in pts)
    if lmax - lmin < 12:
        return None
    seuil = lmin + seuil_rel * (lmax - lmin)
    enc = [p for p in pts if lum(p[2]) >= seuil]
    if len(enc) < 12:
        return None
    ys = [p[1] for p in enc]
    xs = [p[0] for p in enc]
    v = [sorted(p[2][i] for p in enc) for i in range(3)]
    return (min(xs), max(xs), min(ys), max(ys),
            tuple(v[i][len(v[i]) // 2] for i in range(3)), len(enc))


def dire(nom, r, ech=3.6):
    if r is None:
        print("  %-38s  -- AUCUNE ENCRE DETECTEE --" % nom)
        return
    x0, x1, y0, y1, c, n = r
    print("  %-38s  y=%d..%d  h=%d px (%.2f CSS)  x=%d..%d  couleur=%s  n=%d"
          % (nom, y0, y1, y1 - y0 + 1, (y1 - y0 + 1) / ech, x0, x1, c, n))


print("### REFERENCE cadre 131 (1080x2102) ###")
im = Image.open(REF).convert("RGB")
print("taille", im.size)
p = im.load()
dire("enseigne b  'L' de Le dossier", bloc(p, 305, 350, 490, 580))
dire("enseigne i  sous-titre (1re ligne)", bloc(p, 110, 970, 583, 610))
dire(".pi i  col1 'LA COMPTABILITE'", bloc(p, 110, 345, 900, 930))
dire(".pi i  col2 'CE QUI SORT DES'", bloc(p, 410, 670, 900, 930))
dire(".pi i  col3 'LE TRAIN DE VIE'", bloc(p, 720, 985, 900, 930))
dire(".pi b  col1 'On vous'", bloc(p, 110, 345, 1100, 1135))
dire(".pi .cle col1 'watched'", bloc(p, 110, 345, 1175, 1200))
dire(".pi b  col2 'ca se voit'", bloc(p, 420, 660, 1100, 1140))
dire(".pi .cle col2 'visible'", bloc(p, 420, 660, 1143, 1168))
dire(".pi b  col3 'discret'", bloc(p, 730, 970, 1100, 1135))
dire(".pi .cle col3 'quiet'", bloc(p, 730, 970, 1143, 1172))
dire(".fen b  '01' col1", bloc(p, 140, 240, 715, 775))
dire(".fen>span col1 'PISTES CHAUDES'", bloc(p, 80, 330, 780, 805))
dire(".pann b  'On peut etre propre...'", bloc(p, 85, 940, 1620, 1700))
dire(".cta6 'ACHETER DU RENSEIGNEMENT'", bloc(p, 230, 850, 1925, 1975))
dire(".note6 1re ligne", bloc(p, 160, 920, 2020, 2050))
print()

print("### CAPTURE Pistes (1080x2400) ###")
im = Image.open(CAP).convert("RGB")
print("taille", im.size)
p = im.load()
dire("enseigne b  'L' de Le dossier", bloc(p, 305, 350, 560, 650))
dire("enseigne i  sous-titre (1re ligne)", bloc(p, 110, 970, 655, 685))
dire(".pi i  col1 'LA COMPTABILITE'", bloc(p, 110, 345, 1000, 1030))
dire(".pi i  col2 'CE QUI SORT DES'", bloc(p, 410, 670, 1000, 1030))
dire(".pi i  col3 'LE TRAIN DE VIE'", bloc(p, 720, 985, 1000, 1030))
dire(".pi b  col1 '—'", bloc(p, 110, 345, 1205, 1240))
dire(".pi .cle col1 'pas encore sur la table'", bloc(p, 110, 345, 1243, 1275))
dire(".pi b  col2 'ca se voit'", bloc(p, 420, 660, 1200, 1240))
dire(".pi .cle col2 'Ca se remarque'", bloc(p, 420, 660, 1243, 1275))
dire(".pi b  col3 'discret'", bloc(p, 730, 970, 1200, 1240))
dire(".pi .cle col3 (ATTENDU) ", bloc(p, 730, 970, 1241, 1290))
dire(".fen b  '01' col1", bloc(p, 140, 240, 790, 850))
dire(".fen>span col1 'PISTES CHAUDES'", bloc(p, 80, 330, 855, 885))
dire(".pann b  'On peut etre propre...'", bloc(p, 85, 940, 1670, 1750))
dire(".cta6 'ACHETER DU RENSEIGNEMENT'", bloc(p, 230, 850, 1975, 2025))
dire(".note6 1re ligne", bloc(p, 150, 930, 2070, 2100))
