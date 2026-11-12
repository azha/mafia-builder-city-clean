#!/usr/bin/env python3
# m06 — BAS DU VIEWPORT DE LA LISTE (correction de m05, qui debordait sur le panneau suivant).
# Repere : le fond INTERIEUR de la liste est plus sombre (lum ~13) que le fond du grand panneau
#   qui l'entoure (lum ~16-20). Le bas du viewport = le y ou la mediane de luminance remonte et y reste.
# On n'echantillonne QUE x=200..340 et x=620..700, deux colonnes sans texte ni bouton dans la rangee 4,
#   pour ne pas confondre « encre » et « fond ».
# Controle positif : la meme mesure sur la REFERENCE doit rendre le bas de la boite liste
#   (cadre-173 : ~1540 ; cadre-175/176 : ~1674 — valeurs deja vues par m04 avec un autre instrument).
# Controle negatif : sur une colonne hors panneau (x=5..12, le fond d'ecran), aucun saut attendu.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def med_lum(im, y, bandes):
    px = im.load()
    v = []
    for x0, x1 in bandes:
        v += [(px[x, y][0] + px[x, y][1] + px[x, y][2]) / 3.0 for x in range(x0, x1, 2)]
    v.sort()
    return v[len(v) // 2]

BANDES = [(200, 340), (620, 700)]

def bas_viewport(path, y_depart, y_fin, etiquette, bandes=BANDES):
    im = Image.open(path).convert("RGB")
    print("%-12s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    serie = [(y, med_lum(im, y, bandes)) for y in range(y_depart, min(y_fin, im.size[1]))]
    base = sorted(v for _, v in serie)[len(serie) // 10]  # fond sombre du viewport
    seuil = base + 3.0
    bas = None
    for i, (y, v) in enumerate(serie):
        if v > seuil and all(w > seuil for _, w in serie[i:i + 8]):
            bas = y - 1
            break
    print("    fond viewport lum=%.1f  seuil=%.1f  -> BAS DU VIEWPORT y=%s" % (base, seuil, bas))
    return bas

print("### CONTROLE POSITIF — REFERENCES ###")
for f, y0, y1 in (("cadre-173.png", 1330, 1620), ("cadre-174.png", 1330, 1620),
                  ("cadre-175.png", 1330, 1760), ("cadre-176.png", 1330, 1760)):
    bas_viewport(os.path.join(BASE, "reference", f), y0, y1, f[:12])
print()

print("### CAPTURES 1080x1920 — bas du viewport et part visible de la rangee 4 ###")
HAUT_R4_1920, H_RANGEE_1920 = 1206, 100
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a 1920"), ("E14b_Renseignement_1080x1920.png", "E14b 1920"),
             ("E14c_Renseignement_1080x1920.png", "E14c 1920"), ("E14d_Renseignement_1080x1920.png", "E14d 1920")):
    b = bas_viewport(os.path.join(BASE, "captures", f), 1196, 1330, e)
    if b:
        vis = b - HAUT_R4_1920 + 1
        print("    rangee 4 : haut y=%d, coupee a y=%d -> %d px img sur %d = %.0f %% VISIBLE (%.0f %% coupee)"
              % (HAUT_R4_1920, b, vis, H_RANGEE_1920, 100.0 * vis / H_RANGEE_1920,
                 100.0 - 100.0 * vis / H_RANGEE_1920))
print()

print("### CAPTURES 1080x2400 ###")
HAUT_R4_2400 = 1307
for f, e in (("E14a_Renseignement_1080x2400.png", "E14a 2400"), ("E14b_Renseignement_1080x2400.png", "E14b 2400"),
             ("E14c_Renseignement_1080x2400.png", "E14c 2400"), ("E14d_Renseignement_1080x2400.png", "E14d 2400")):
    b = bas_viewport(os.path.join(BASE, "captures", f), 1297, 1600, e)
    if b:
        vis = b - HAUT_R4_2400 + 1
        print("    rangee 4 : haut y=%d, bas viewport y=%d -> %d px img sur %d = %.0f %% VISIBLE"
              % (HAUT_R4_2400, b, vis, H_RANGEE_1920, 100.0 * vis / H_RANGEE_1920))
print()

print("### CONTROLE NEGATIF : colonne hors panneau x=5..12 (fond d'ecran) ###")
bas_viewport(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 1196, 1330, "E14a fond",
             bandes=[(5, 12)])
