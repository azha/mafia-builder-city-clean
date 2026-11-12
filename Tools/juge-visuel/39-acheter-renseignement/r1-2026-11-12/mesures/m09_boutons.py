#!/usr/bin/env python3
# m09 — LE BOUTON « RENSEIGNEMENT » : boite, bord, remplissage, et l'etat ETEINT (E14d rangee 2).
# Methode : dans la bande de chaque rangee, on cherche la boite du bouton par son BORD
#   (pixel nettement plus clair que le fond de la rangee) ; on rend bbox, couleur de bord
#   (mediane sur le trait haut) et remplissage (mediane d'une fenetre au centre, >= 3 px de tout bord).
# REPERES (m02) : X ref 21..1058 <-> capture 18..1061 (x1,0058) ; rangees ref h=108 / capture h=100.
# Controle positif : la couleur de bord des boutons ALLUMES doit etre la meme d'une rangee a l'autre
#   dans une meme image (meme token) — et la largeur du bouton doit etre la meme en ref et en capture
#   a l'echelle X. Controle negatif : la rangee 4 (« PARTI ») n'a PAS de bouton -> aucune boite trouvee.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def med_rgb(im, x0, x1, y0, y1):
    px = im.load()
    rs, gs, bs = [], [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            r, g, b = px[x, y]
            rs.append(r); gs.append(g); bs.append(b)
    f = lambda v: sorted(v)[len(v) // 2]
    return (f(rs), f(gs), f(bs))

def boite_bouton(im, y0, y1, xg=640, xd=1020, marge=14):
    """bord = pixel dont la luminance depasse le fond de rangee + marge"""
    px = im.load()
    fond = med_rgb(im, xg, xg + 20, y0 + 6, y1 - 6)
    lf = sum(fond) / 3.0
    pts = [(x, y) for y in range(y0, y1) for x in range(xg, xd)
           if sum(px[x, y]) / 3.0 >= lf + marge]
    if len(pts) < 40:
        return None, fond
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return (min(xs), min(ys), max(xs), max(ys)), fond

def passe(path, rangees, etiquette, facteur=1.0):
    im = Image.open(path).convert("RGB")
    print("%-11s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    for nom, (y0, y1) in rangees.items():
        bb, fond = boite_bouton(im, y0, y1)
        if bb is None:
            print("    %-10s : AUCUNE boite de bouton (fond rangee=%s)" % (nom, fond)); continue
        x0, yy0, x1, yy1 = bb
        bord = med_rgb(im, x0 + 20, x1 - 20, yy0, yy0 + 2)
        cx0, cx1 = x0 + 8, x0 + 26
        rempl = med_rgb(im, cx0, cx1, yy0 + 6, yy1 - 6)
        print("    %-10s : bbox x=%4d..%4d y=%4d..%4d  L=%3d px img = %5.1f px CSS  H=%2d px img = %4.1f px CSS"
              % (nom, x0, x1, yy0, yy1, x1 - x0 + 1, (x1 - x0 + 1) / 3.6, yy1 - yy0 + 1, (yy1 - yy0 + 1) / 3.6))
        print("                 bord(trait haut)=%s   remplissage(coin interieur)=%s   fond rangee=%s"
              % (bord, rempl, fond))
    print()

REF = {"r1": (854, 962), "r2": (972, 1080), "r3": (1091, 1199), "r4 (PARTI)": (1210, 1318)}
CAP = {"r1": (875, 974), "r2": (985, 1085), "r3": (1096, 1195)}

print("=== REFERENCE ===")
for f, e in (("cadre-173.png", "ref 173"), ("cadre-174.png", "ref 174"),
             ("cadre-175.png", "ref 175"), ("cadre-176.png", "ref 176")):
    passe(os.path.join(BASE, "reference", f), REF, e)

print("=== CAPTURES 1080x1920 ===")
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a"), ("E14b_Renseignement_1080x1920.png", "E14b"),
             ("E14c_Renseignement_1080x1920.png", "E14c"), ("E14d_Renseignement_1080x1920.png", "E14d")):
    passe(os.path.join(BASE, "captures", f), CAP, e)
