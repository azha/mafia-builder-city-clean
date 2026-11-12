#!/usr/bin/env python3
# m11 — BOITE DU BOUTON par ses DEUX TRAITS de bord (corrige m10, qui melait le bord et l'etiquette d'etat).
# Un bouton encadre donne, dans sa bande de rangee, deux y ou un TRES grand nombre de x consecutifs
#   different du fond de rangee : le trait haut et le trait bas. Entre les deux, seul le libelle.
# Rend : haut, bas, hauteur ; gauche, droite, largeur ; couleur du trait ; couleur du libelle ;
#        hauteur de CAPITALE du libelle (ce que l'oeil voit).
# REPERES (m02) : X ref 21..1058 <-> capture 18..1061 (x1,0058) ; 1 px CSS = 3,6 px image des DEUX cotes.
# Controle positif : les 3 boutons allumes de cadre-173 doivent rendre la MEME hauteur et la MEME largeur
#   (meme composant repete) ; idem pour les captures. Un instrument qui les rend differents ne mesure pas.
# Controle negatif : applique a la rangee 4 (« PARTI », sans bouton) il ne doit trouver AUCUN trait.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def med_rgb(im, x0, x1, y0, y1):
    px = im.load(); acc = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            for i, v in enumerate(px[x, y]):
                acc[i].append(v)
    return tuple(sorted(c)[len(c) // 2] for c in acc)

def lum(p):
    return sum(p) / 3.0

def boite(im, y0, y1, xg, xd):
    px = im.load()
    fond = med_rgb(im, xg, xg + 8, y0, y1)
    lf = lum(fond)
    comptes = []
    for y in range(y0, y1):
        n = sum(1 for x in range(xg, xd) if abs(lum(px[x, y]) - lf) > 10)
        comptes.append((y, n))
    larg = xd - xg
    traits = [y for y, n in comptes if n > 0.80 * larg]
    if len(traits) < 2:
        return None
    haut, bas = traits[0], traits[-1]
    # bords gauche/droite sur le trait haut
    xs = [x for x in range(xg, xd) if abs(lum(px[x, haut]) - lf) > 10]
    g, d = xs[0], xs[-1]
    coul_trait = med_rgb(im, g + 20, d - 20, haut, haut + 2)
    # libelle : lignes entre les deux traits ou il y a de l'encre
    inter = [y for y in range(haut + 4, bas - 3)
             if sum(1 for x in range(g + 6, d - 6) if abs(lum(px[x, y]) - lf) > 25) >= 3]
    cap = (inter[-1] - inter[0] + 1) if inter else 0
    coul_lib = None
    if inter:
        ech = [px[x, y] for y in inter for x in range(g + 6, d - 6)
               if lum(px[x, y]) - lf > 40]
        if ech:
            coul_lib = tuple(sorted(c)[len(c) // 2] for c in zip(*ech))
    return dict(haut=haut, bas=bas, h=bas - haut + 1, g=g, d=d, l=d - g + 1,
                trait=coul_trait, libelle=coul_lib, cap=cap, fond=fond)

def rapport(r, nom, pref=""):
    if r is None:
        print("%s    %-11s : AUCUN trait de bouton" % (pref, nom)); return
    print("%s    %-11s : boite x=%4d..%4d (L=%3d px img = %5.1f CSS)  y=%4d..%4d (H=%3d px img = %5.1f CSS)"
          % (pref, nom, r["g"], r["d"], r["l"], r["l"] / 3.6, r["haut"], r["bas"], r["h"], r["h"] / 3.6))
    print("%s                  trait=%s  libelle=%s  hauteur capitale=%d px img = %.1f px CSS  fond rangee=%s"
          % (pref, r["trait"], r["libelle"], r["cap"], r["cap"] / 3.6, r["fond"]))

REF = {"r1": (872, 950), "r2": (990, 1068), "r3": (1109, 1187), "r4 PARTI": (1228, 1306)}
CAP = {"r1": (885, 965), "r2": (995, 1075), "r3": (1106, 1186)}

print("=== REFERENCE (x=700..970) ===")
for f, e in (("cadre-173.png", "ref 173"), ("cadre-174.png", "ref 174 r1 achetee"),
             ("cadre-176.png", "ref 176 r2 eteinte")):
    im = Image.open(os.path.join(BASE, "reference", f)).convert("RGB")
    print("%-20s <- %s taille=%s" % (e, f, im.size))
    for nom, (a, b) in REF.items():
        rapport(boite(im, a, b, 700, 970), nom)
    print()

print("=== CAPTURES 1080x1920 (x=710..980) ===")
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a"), ("E14b_Renseignement_1080x1920.png", "E14b r1 achetee"),
             ("E14d_Renseignement_1080x1920.png", "E14d r2 eteinte")):
    im = Image.open(os.path.join(BASE, "captures", f)).convert("RGB")
    print("%-20s <- %s taille=%s" % (e, f, im.size))
    for nom, (a, b) in CAP.items():
        rapport(boite(im, a, b, 710, 980), nom)
    print()
