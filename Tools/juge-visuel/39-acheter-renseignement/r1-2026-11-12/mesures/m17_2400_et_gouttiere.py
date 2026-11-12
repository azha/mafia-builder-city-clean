#!/usr/bin/env python3
# m17 — (a) le panneau de refus a 1080x2400 ; (b) GOUTTIERE : tout le contenu reste-t-il
#        dans le rect du grand panneau or ? ; (c) la barre d'onglets du shell recouvre-t-elle
#        quelque chose du panneau ?
# Methode (b) : pour chaque ligne y du panneau, on cherche le pixel d'encre (lum > 45) le plus
#   a gauche et le plus a droite, et on verifie qu'il tombe a l'INTERIEUR du liseré or (x=18..1061
#   en capture, x=21..1058 en reference, cf. m02).
# Controle positif : la reference doit passer la gouttiere sans aucune ligne en faute.
# Controle negatif : on relance le test avec un rect volontairement trop etroit (x=200..800) :
#   il DOIT signaler des fautes, sinon le test ne teste rien.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p): return sum(p) / 3.0

def med_rgb(im, x0, x1, y0, y1):
    px = im.load(); acc = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            for i, v in enumerate(px[x, y]): acc[i].append(v)
    return tuple(sorted(c)[len(c) // 2] for c in acc)

def panneau_bas(path, y0, y1, etiquette, x0=40, x1=1040):
    im = Image.open(path).convert("RGB")
    px = im.load()
    fond = lum(med_rgb(im, x0 + 10, x0 + 30, y0, y0 + 10))
    traits = [y for y in range(y0, min(y1, im.size[1]))
              if sum(1 for x in range(x0, x1, 2) if lum(px[x, y]) > fond + 5) > 0.90 * ((x1 - x0) // 2)]
    if len(traits) < 2:
        print("%-20s <- %s taille=%s : pas de boite" % (etiquette, os.path.basename(path), im.size)); return
    h, b = traits[0], traits[-1]
    fondp = lum(med_rgb(im, 85, 105, h + 4, b - 2))
    enc = [y for y in range(h + 4, b - 2)
           if sum(1 for x in range(85, 1010, 2) if abs(lum(px[x, y]) - fondp) > 28) >= 4]
    vide = b - enc[-1] if enc else -1
    print("%-20s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    print("    boite y=%4d..%4d  H=%3d px img = %5.1f px CSS ; derniere encre y=%d ; VIDE sous le texte = %d px img = %.1f px CSS (%.0f %% du panneau)"
          % (h, b, b - h + 1, (b - h + 1) / 3.6, enc[-1] if enc else -1, vide, vide / 3.6, 100.0 * vide / (b - h + 1)))

def gouttiere(path, xg, xd, ytop, ybas, etiquette, seuil=45):
    im = Image.open(path).convert("RGB")
    px = im.load()
    fautes = []
    for y in range(ytop, min(ybas, im.size[1])):
        xs = [x for x in range(0, im.size[0]) if lum(px[x, y]) > seuil]
        if not xs: continue
        if xs[0] < xg or xs[-1] > xd:
            fautes.append((y, xs[0], xs[-1]))
    print("%-24s <- %-34s taille=%s  rect autorise x=%d..%d, y=%d..%d"
          % (etiquette, os.path.basename(path), im.size, xg, xd, ytop, ybas))
    print("    lignes en debordement : %d %s" % (len(fautes), ("(ex. %s)" % (fautes[:3],)) if fautes else "-> AUCUN DEBORDEMENT"))
    return len(fautes)

print("=== (a) PANNEAU DE REFUS a 1080x2400 (compare : ref176 = 191 px img ; E14d 1920 = 252) ===")
panneau_bas(os.path.join(BASE, "captures", "E14c_Renseignement_1080x2400.png"), 1780, 2040, "E14c 2400 refus")
panneau_bas(os.path.join(BASE, "captures", "E14d_Renseignement_1080x2400.png"), 1790, 2040, "E14d 2400 refus")
panneau_bas(os.path.join(BASE, "captures", "E14a_Renseignement_1080x2400.png"), 1750, 2040, "E14a 2400 encart")
print()

print("=== (b) GOUTTIERE — controle positif : la REFERENCE ne doit rien faire deborder ===")
gouttiere(os.path.join(BASE, "reference", "cadre-173.png"), 21, 1058, 470, 2070, "ref 173")
gouttiere(os.path.join(BASE, "reference", "cadre-176.png"), 21, 1058, 470, 2070, "ref 176")
print()
print("=== GOUTTIERE — captures (rect or x=18..1061) ===")
for f, e, yt, yb in (("E14a_Renseignement_1080x1920.png", "E14a 1920", 440, 1735),
                     ("E14b_Renseignement_1080x1920.png", "E14b 1920", 440, 1735),
                     ("E14c_Renseignement_1080x1920.png", "E14c 1920", 440, 1735),
                     ("E14d_Renseignement_1080x1920.png", "E14d 1920", 440, 1735),
                     ("E14c_Renseignement_1080x2400.png", "E14c 2400", 540, 2215),
                     ("E14d_Renseignement_1080x2400.png", "E14d 2400", 540, 2215)):
    gouttiere(os.path.join(BASE, "captures", f), 18, 1061, yt, yb, e)
print()
print("=== CONTROLE NEGATIF : meme test avec un rect volontairement trop etroit (x=200..800) ===")
gouttiere(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 200, 800, 440, 1735, "E14a rect faux")
