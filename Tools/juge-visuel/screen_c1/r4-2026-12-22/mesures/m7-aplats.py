# m7 — LES APLATS qui font la matiere de l'ecran : fond du panneau, fond du PUITS de liste,
# fond d'une CARTE, fond d'un RANG, fond du CTA. Mediane d'une fenetre 13x13, a >= 3 px de
# tout bord (regle du mandat : la frange d'anti-crenelage entoure chaque forme).
# Controle POSITIF : fond du panneau hors puits (connu egal — mesure deja par m2 : (12,18,28)).
# Controle NEGATIF : fond du puits (la maquette l'eteint bien plus que les cartes).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m7 : aplats ==")

# points choisis a >= 8 px de tout bord mesure par m1/m4/m5
POINTS = {
    "REF125": {
        "fond du panneau (a gauche du bandeau-titre)": (80, 540),
        "fond du PUITS (zone vide sous le 3e rang)":   (540, 1700),
        "fond du PUITS (entre 2 rangs)":               (540, 1316),
        "fond d'une CARTE de une":                     (540, 1090),
        "fond d'un RANG non actif":                    (600, 1375),
        "fond du CTA":                                 (120, 1948),
    },
    "CAP073": {
        "fond du panneau (a gauche du bandeau-titre)": (80, 610),
        "fond du PUITS (entre 2 cartes)":              (540, 1194),
        "fond du PUITS (entre 2 cartes, 2e gouttiere)": (540, 1519),
        "fond d'une CARTE de une":                     (540, 1150),
        "fond du CTA":                                 (120, 2010),
    },
    "CAP131": {
        "fond du PUITS (entre 2 rangs)":               (600, 1782),
        "fond d'un RANG non actif":                    (600, 1840),
        "fond d'une CARTE de une":                     (540, 1340),
    },
}

ref = {}
for cle, pts in POINTS.items():
    im = ouvrir(cle)
    for nom, (x, y) in pts.items():
        c = mediane_fenetre(im, x, y, demi=6)
        print("   %-8s %-46s (%4d,%4d) RGB %-16s luminance %.5f" % (cle, nom, x, y, str(c), luminance(c)))
    print()

print("== comparaisons qui decident ==")
im_r = ouvrir("REF125"); im_c = ouvrir("CAP073"); im_b = ouvrir("CAP131")
puits_r = mediane_fenetre(im_r, 540, 1700, demi=6)
carte_r = mediane_fenetre(im_r, 540, 1090, demi=6)
puits_c = mediane_fenetre(im_c, 540, 1194, demi=6)
carte_c = mediane_fenetre(im_c, 540, 1150, demi=6)
rang_r = mediane_fenetre(im_r, 600, 1375, demi=6)
rang_c = mediane_fenetre(im_b, 600, 1840, demi=6)
print("   PUITS  ref %s vs jeu %s  -> delta par canal %s"
      % (puits_r, puits_c, tuple(a - b for a, b in zip(puits_c, puits_r))))
print("   CARTE  ref %s vs jeu %s  -> delta par canal %s"
      % (carte_r, carte_c, tuple(a - b for a, b in zip(carte_c, carte_r))))
print("   RANG   ref %s vs jeu %s  -> delta par canal %s"
      % (rang_r, rang_c, tuple(a - b for a, b in zip(rang_c, rang_r))))
print()
print("   ECART CARTE/PUITS (c'est lui qui fait voir le puits) :")
print("      ref : contraste %.3f:1 (delta de luminance %.5f)"
      % (contraste(carte_r, puits_r), luminance(carte_r) - luminance(puits_r)))
print("      jeu : contraste %.3f:1 (delta de luminance %.5f)"
      % (contraste(carte_c, puits_c), luminance(carte_c) - luminance(puits_c)))
