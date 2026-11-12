#!/usr/bin/env python3
# m16 — COUCHE GLOBALE + RYTHME VERTICAL, sur la SEULE region comparable : le grand panneau or.
# En Y il n'y a pas de rapport d'echelle (dossier.md) : tout est exprime en % de la HAUTEUR DU PANNEAU.
# (a) boite du panneau or (haut/bas de son liseré, sur la colonne du bord gauche) ;
# (b) palette : histogramme quantifie (16 couleurs) sur le panneau, en % d'aire ;
# (c) luminance moyenne et densite (part d'aire au-dessus de lum 45 = « encre ») ;
# (d) rythme : position en % de la hauteur du panneau des grandes frontieres
#     (haut de la liste, bas de la liste, haut du panneau bas, bas du panneau bas, pied).
# Controle positif : la palette dominante doit etre la MEME famille (bleus nuit) des deux cotes ;
#   la largeur du panneau est deja controlee par m02 (1038 vs 1044 px img, ecart 0,6 %).
# Controle negatif : la meme palette calculee sur une image noire rend 100 % de noir.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def est_or(p): return p[0] >= 110 and p[1] >= 80 and p[0] - p[2] >= 45

def bornes_panneau(im, x):
    px = im.load()
    ys = [y for y in range(im.size[1]) if est_or(px[x, y])]
    return (min(ys), max(ys)) if ys else None

def couche(path, xbord, etiquette):
    im = Image.open(path).convert("RGB")
    print("%-16s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    b = bornes_panneau(im, xbord)
    if not b:
        print("    pas de bord or a x=%d" % xbord); return None
    haut, bas = b
    H = bas - haut + 1
    print("    PANNEAU OR : y=%4d..%4d  H=%4d px img (bord gauche x=%d)" % (haut, bas, H, xbord))
    reg = im.crop((xbord, haut, im.size[0] - xbord, bas + 1))
    q = reg.quantize(colors=8, method=Image.MEDIANCUT).convert("RGB")
    cols = sorted(q.getcolors(1 << 20), reverse=True)
    tot = reg.size[0] * reg.size[1]
    print("    palette (8 couleurs quantifiees) :")
    for n, c in cols[:6]:
        print("        %-16s %5.1f %%" % (str(c), 100.0 * n / tot))
    px = reg.load()
    s = 0; enc = 0; cnt = 0
    for y in range(0, reg.size[1], 2):
        for x in range(0, reg.size[0], 2):
            l = sum(px[x, y]) / 3.0
            s += l; cnt += 1
            if l > 45: enc += 1
    print("    luminance moyenne = %.1f/255 ; densite d'encre (lum > 45) = %.1f %% de l'aire"
          % (s / cnt, 100.0 * enc / cnt))
    return haut, bas, H

def rythme(etiquette, haut, H, reperes):
    print("    rythme vertical (en %% de la hauteur du panneau, H=%d) :" % H)
    for nom, y in reperes.items():
        print("        %-28s y=%4d  ->  %5.1f %%" % (nom, y, 100.0 * (y - haut) / H))
    print()

print("=== REFERENCE cadre-173 ===")
r = couche(os.path.join(BASE, "reference", "cadre-173.png"), 23, "ref 173")
rythme("ref173", r[0], r[2], {"haut boite liste": 828, "rangee 1 haut": 854, "rangee 4 bas": 1317,
                              "bas boite liste": 1540, "haut panneau bas": 1635,
                              "bas panneau bas": 1959, "pied ligne 1": 2019})

print("=== REFERENCE cadre-176 (refus) ===")
r = couche(os.path.join(BASE, "reference", "cadre-176.png"), 23, "ref 176")
rythme("ref176", r[0], r[2], {"haut boite liste": 828, "rangee 1 haut": 854, "rangee 4 bas": 1317,
                              "bas boite liste": 1674, "haut panneau bas": 1769,
                              "bas panneau bas": 1959, "pied ligne 1": 2019})

print("=== CAPTURE E14a 1080x1920 ===")
r = couche(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 20, "E14a 1920")
rythme("E14a", r[0], r[2], {"haut boite liste": 853, "rangee 1 haut": 875, "rangee 4 bas (COUPEE)": 1247,
                            "bas boite liste": 1247, "haut panneau bas": 1280,
                            "bas panneau bas": 1561, "pied ligne 1": 1598})

print("=== CAPTURE E14d 1080x1920 (refus) ===")
r = couche(os.path.join(BASE, "captures", "E14d_Renseignement_1080x1920.png"), 20, "E14d 1920")
rythme("E14d", r[0], r[2], {"haut boite liste": 853, "rangee 1 haut": 875, "rangee 4 bas (COUPEE)": 1273,
                            "bas boite liste": 1273, "haut panneau bas": 1310,
                            "bas panneau bas": 1561, "pied ligne 1": 1598})

print("=== CAPTURE E14d 1080x2400 ===")
r = couche(os.path.join(BASE, "captures", "E14d_Renseignement_1080x2400.png"), 20, "E14d 2400")

print("=== CONTROLE NEGATIF : palette d'une image noire ===")
n = Image.new("RGB", (400, 400), (0, 0, 0))
q = n.quantize(colors=8).convert("RGB")
print("    taille=%s  ->  %s" % (n.size, q.getcolors(1 << 20)[:2]))
