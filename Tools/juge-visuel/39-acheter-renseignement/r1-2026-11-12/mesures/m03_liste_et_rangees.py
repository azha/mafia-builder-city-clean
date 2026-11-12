#!/usr/bin/env python3
# m03 — LA LISTE DES ACTEURS : boite du viewport, boites des 4 rangees, et la question « la 4e rangee est-elle coupee ? »
# Methode : profil vertical de la luminance mediane sur une bande x interieure a la liste.
#   Une rangee = plage de y ou la mediane depasse nettement le fond quasi-noir de la liste.
# Controle positif : dans la REFERENCE, la detection doit rendre EXACTEMENT 4 rangees pour les 4 cadres.
# Controle negatif : la meme detection sur une bande x hors liste (marge gauche du panneau) doit rendre 0 rangee.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def mediane(v):
    v = sorted(v)
    return v[len(v) // 2]

def profil(im, x0, x1, y0, y1):
    px = im.load()
    out = []
    for y in range(y0, y1):
        ech = [sum(px[x, y]) / 3.0 for x in range(x0, x1, 4)]
        out.append(mediane(ech))
    return out

def plages(prof, y0, seuil, mini=12):
    res = []
    deb = None
    for i, v in enumerate(prof):
        if v >= seuil and deb is None:
            deb = i
        elif v < seuil and deb is not None:
            if i - deb >= mini:
                res.append((y0 + deb, y0 + i - 1))
            deb = None
    if deb is not None and len(prof) - deb >= mini:
        res.append((y0 + deb, y0 + len(prof) - 1))
    return res

def analyse(path, x0, x1, y0, y1, seuil, etiquette, px_css=3.6):
    im = Image.open(path).convert("RGB")
    print("%s  <- %s  taille=%s  (bande x=%d..%d, y=%d..%d, seuil=%d)" %
          (etiquette, os.path.basename(path), im.size, x0, x1, y0, y1, seuil))
    pr = profil(im, x0, x1, y0, y1)
    rs = plages(pr, y0, seuil)
    for i, (a, b) in enumerate(rs, 1):
        print("    rangee %d : y=%4d..%4d  hauteur=%3d px img = %5.1f px CSS" % (i, a, b, b - a + 1, (b - a + 1) / px_css))
    print("    -> %d rangee(s) detectee(s)" % len(rs))
    return rs

print("=== REFERENCE : liste, bande x=300..900 (interieur des rangees, hors icone et hors bouton) ===")
ref = {}
for f in ("cadre-173.png", "cadre-174.png", "cadre-175.png", "cadre-176.png"):
    ref[f] = analyse(os.path.join(BASE, "reference", f), 300, 900, 820, 1700, 18, f)
    print()

print("=== CAPTURES 1080x1920 : meme bande x=300..900 ===")
cap = {}
for f in ("E14a_Renseignement_1080x1920.png", "E14b_Renseignement_1080x1920.png",
          "E14c_Renseignement_1080x1920.png", "E14d_Renseignement_1080x1920.png"):
    cap[f] = analyse(os.path.join(BASE, "captures", f), 300, 900, 850, 1320, 18, f)
    print()

print("=== CAPTURES 1080x2400 ===")
for f in ("E14a_Renseignement_1080x2400.png", "E14b_Renseignement_1080x2400.png",
          "E14c_Renseignement_1080x2400.png", "E14d_Renseignement_1080x2400.png"):
    analyse(os.path.join(BASE, "captures", f), 300, 900, 1050, 1800, 18, f)
    print()

print("=== CONTROLE NEGATIF : bande x=30..60 (marge, hors liste) sur cadre-173 et E14a ===")
analyse(os.path.join(BASE, "reference", "cadre-173.png"), 30, 60, 820, 1700, 18, "ref marge")
analyse(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 30, 60, 850, 1320, 18, "cap marge")
