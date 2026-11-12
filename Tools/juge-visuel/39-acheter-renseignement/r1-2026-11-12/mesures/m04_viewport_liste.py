#!/usr/bin/env python3
# m04 — LE VIEWPORT DE LA LISTE : ou commence et ou finit la boite qui contient les rangees,
#        et ou tombe le bas de la 4e rangee (« Avocat ... PARTI »).
# Methode : la boite de la liste a un liseré horizontal continu ; on le trouve en comptant,
#   pour chaque y, le nombre de x (dans la largeur du panneau) dont la luminance depasse le fond.
#   Un liseré = pic etroit et TRES large en x. Les rangees = plages larges en y.
# Controle positif : la largeur detectee du liseré doit valoir la largeur du panneau interieur
#   (~ meme valeur en reference et en capture, a l'echelle X 1,000 du dossier).
# Controle negatif : on imprime aussi le profil dans une zone vide (sous le pied) -> aucun liseré.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def largeur_claire(im, y, x0, x1, seuil):
    px = im.load()
    return sum(1 for x in range(x0, x1) if sum(px[x, y]) / 3.0 >= seuil)

def balayage(path, y0, y1, x0, x1, seuil, etiquette):
    im = Image.open(path).convert("RGB")
    print("%s <- %s taille=%s" % (etiquette, os.path.basename(path), im.size))
    larg = x1 - x0
    prec = None
    for y in range(y0, y1):
        n = largeur_claire(im, y, x0, x1, seuil)
        etat = "LARGE" if n > 0.85 * larg else ("moyen" if n > 0.3 * larg else "vide")
        if etat != prec:
            print("    y=%4d  n=%4d/%4d  %s" % (y, n, larg, etat))
            prec = etat
    print()

print("### REFERENCE cadre-173 : du haut de la liste au pied (seuil 14) ###")
balayage(os.path.join(BASE, "reference", "cadre-173.png"), 800, 1620, 60, 1020, 14, "ref173")

print("### REFERENCE cadre-175 (refus) ###")
balayage(os.path.join(BASE, "reference", "cadre-175.png"), 800, 1800, 60, 1020, 14, "ref175")

print("### CAPTURE E14a 1920 ###")
balayage(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 830, 1360, 60, 1020, 14, "E14a1920")

print("### CAPTURE E14c 1920 (refus) ###")
balayage(os.path.join(BASE, "captures", "E14c_Renseignement_1080x1920.png"), 830, 1360, 60, 1020, 14, "E14c1920")
