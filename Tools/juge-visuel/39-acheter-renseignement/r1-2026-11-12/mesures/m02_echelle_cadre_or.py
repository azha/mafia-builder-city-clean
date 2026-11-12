#!/usr/bin/env python3
# m02 — REPERES : le cadre or du grand panneau (bord gauche / bord droit) dans la reference et dans les captures.
# C'est l'etalon de l'axe X annonce par dossier.md (rapport capture/reference = 1,000 en X).
# Controle positif : la largeur du cadre or doit etre IDENTIQUE (<= 2 px) entre reference et capture.
# Controle negatif : la meme detection sur une bande SANS cadre (y dans le ciel du decor) ne doit rien trouver.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def est_or(p):
    r, g, b = p
    return r > 110 and g > 80 and b < 110 and r - b > 45

def bords_or(im, y):
    px = im.load()
    w, _ = im.size
    xs = [x for x in range(w) if est_or(px[x, y])]
    if not xs:
        return None
    return xs[0], xs[-1], len(xs)

def sonde(path, ys, etiquette):
    im = Image.open(path).convert("RGB")
    print("%s  <- %s  taille=%s" % (etiquette, os.path.basename(path), im.size))
    for y in ys:
        r = bords_or(im, y)
        if r is None:
            print("    y=%4d : aucun pixel or" % y)
        else:
            x0, x1, n = r
            print("    y=%4d : or de x=%d a x=%d  (largeur=%d px img = %.1f px CSS)  n=%d" %
                  (y, x0, x1, x1 - x0 + 1, (x1 - x0 + 1) / 3.6, n))

print("== REFERENCE (1080x2102) : bande traversant le cadre or du grand panneau ==")
for f in ("cadre-173.png", "cadre-175.png"):
    sonde(os.path.join(BASE, "reference", f), [1400, 1500], f)

print()
print("== CAPTURES (1080x1920) : meme cadre or ==")
for f in ("E14a_Renseignement_1080x1920.png", "E14c_Renseignement_1080x1920.png"):
    sonde(os.path.join(BASE, "captures", f), [1600, 1650], f)

print()
print("== CAPTURES (1080x2400) ==")
for f in ("E14a_Renseignement_1080x2400.png", "E14c_Renseignement_1080x2400.png"):
    sonde(os.path.join(BASE, "captures", f), [2000, 2050], f)

print()
print("== CONTROLE NEGATIF : bande dans le decor haut (pas de cadre or attendu) ==")
sonde(os.path.join(BASE, "reference", "cadre-173.png"), [320], "ref decor y=320")
sonde(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), [300], "cap decor y=300")
