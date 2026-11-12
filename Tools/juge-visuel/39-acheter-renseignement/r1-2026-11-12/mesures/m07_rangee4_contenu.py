#!/usr/bin/env python3
# m07 — CE QUI RESTE LISIBLE DE LA 4e RANGEE (l'acteur « PARTI », celui qui n'a PAS de bouton :
#        c'est lui qui dit au joueur « ici le geste n'est pas offert »).
# On ne mesure pas une bordure de viewport (trop fragile) : on compte l'ENCRE de chacun des
# trois contenus de la rangee, boite par boite, en reference ET en capture.
#   nom « Avocat » · identifiant « ia.actor.7e90 » · etat « PARTI »
# REPERES (voir m02) : X ref x=21..1058 <-> capture x=18..1061, rapport 1,0058 ; offset -3 px.
#   Y : haut de la rangee 4 ref y=1210 (h=108) <-> capture 1920 y=1206 (h=100) / capture 2400 y=1307 (h=100).
# Controle positif : les MEMES boites sur la rangee 3 (« Greffier / ia.actor.1b44 / INJOIGNABLE »),
#   entiere partout, doivent rendre de l'encre dans les trois boites en reference ET en capture.
# Controle negatif : une boite placee dans le vide de la liste (sous la rangee 4 en reference) -> 0 encre.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def xmap(xr):          # reference -> capture
    return int(round(18 + (xr - 21) * (1044.0 / 1038.0)))

def encre(im, x0, x1, y0, y1, seuil=32):
    px = im.load()
    w, h = im.size
    n = 0
    for y in range(max(0, y0), min(h, y1)):
        for x in range(max(0, x0), min(w, x1)):
            r, g, b = px[x, y]
            if (r + g + b) / 3.0 >= seuil:
                n += 1
    return n

# boites, en coordonnees de la REFERENCE, relatives au haut de la rangee (y_rel sur 108 px)
BOITES = {
    "nom":          (190, 330, 24, 56),
    "identifiant":  (190, 340, 60, 92),
    "etat (droite)": (880, 990, 40, 76),
}

def passe(path, haut_r4, h_r4, est_ref, etiquette):
    im = Image.open(path).convert("RGB")
    print("%-12s <- %-34s taille=%s  (haut rangee y=%d, hauteur %d)" %
          (etiquette, os.path.basename(path), im.size, haut_r4, h_r4))
    for nom, (xa, xb, ya, yb) in BOITES.items():
        if est_ref:
            X0, X1 = xa, xb
        else:
            X0, X1 = xmap(xa), xmap(xb)
        Y0 = haut_r4 + int(round(ya * h_r4 / 108.0))
        Y1 = haut_r4 + int(round(yb * h_r4 / 108.0))
        n = encre(im, X0, X1, Y0, Y1)
        aire = (X1 - X0) * (Y1 - Y0)
        print("    %-14s boite x=%4d..%4d y=%4d..%4d  encre=%5d px (%.1f %% de la boite)  %s" %
              (nom, X0, X1, Y0, Y1, n, 100.0 * n / aire, "ABSENT" if n < 20 else "present"))
    print()

print("=== REFERENCE — rangee 4 (controle : les 3 contenus sont la) ===")
for f in ("cadre-173.png", "cadre-176.png"):
    passe(os.path.join(BASE, "reference", f), 1210, 108, True, "ref " + f[6:9])

print("=== CAPTURES 1080x1920 — rangee 4 ===")
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a 1920"), ("E14b_Renseignement_1080x1920.png", "E14b 1920"),
             ("E14c_Renseignement_1080x1920.png", "E14c 1920"), ("E14d_Renseignement_1080x1920.png", "E14d 1920")):
    passe(os.path.join(BASE, "captures", f), 1206, 100, False, e)

print("=== CAPTURES 1080x2400 — rangee 4 ===")
for f, e in (("E14a_Renseignement_1080x2400.png", "E14a 2400"), ("E14d_Renseignement_1080x2400.png", "E14d 2400")):
    passe(os.path.join(BASE, "captures", f), 1307, 100, False, e)

print("=== CONTROLE POSITIF — rangee 3 (entiere partout) ===")
passe(os.path.join(BASE, "reference", "cadre-173.png"), 1091, 108, True, "ref r3")
passe(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 1096, 99, False, "E14a r3")

print("=== CONTROLE NEGATIF — boites placees dans le vide de la liste (reference, sous la rangee 4) ===")
passe(os.path.join(BASE, "reference", "cadre-173.png"), 1380, 108, True, "ref vide")
