#!/usr/bin/env python3
# m10 — LE BOUTON « RENSEIGNEMENT » proprement dit (corrige m09, qui avait attrape la boite de RANGEE).
# Le bouton allume a un BORD OR ; on le cherche par la teinte (r-b >= 45, r >= 110) dans la bande de rangee.
# On rend : bbox du bord or, couleur du bord (mediane sur le trait haut, >= 3 px des coins),
#           remplissage au CENTRE-GAUCHE (hors glyphes), et l'encre du libelle.
# REPERES (m02) : X ref 21..1058 <-> capture 18..1061 (x1,0058).
# Controle positif : les 3 boutons allumes d'une meme image doivent rendre la MEME bbox en x
#   et la MEME couleur de bord (meme token) ; et la rangee 4 « PARTI » (pas de bouton) -> aucune boite.
# Controle negatif : la rangee 2 de cadre-176 / E14d est ETEINTE -> le detecteur OR ne doit RIEN y trouver.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def est_or(p):
    r, g, b = p
    return r >= 110 and g >= 80 and r - b >= 45

def med_rgb(im, x0, x1, y0, y1):
    px = im.load()
    acc = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            for i, v in enumerate(px[x, y]):
                acc[i].append(v)
    f = lambda v: sorted(v)[len(v) // 2] if v else None
    return tuple(f(c) for c in acc)

def bouton(im, y0, y1, xg=640, xd=1030):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(xg, min(xd, im.size[0])) if est_or(px[x, y])]
    if len(pts) < 60:
        return None, len(pts)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return (min(xs), min(ys), max(xs), max(ys)), len(pts)

def encre_libelle(im, x0, x1, y0, y1, seuil=70):
    px = im.load()
    return sum(1 for y in range(y0, y1) for x in range(x0, x1) if sum(px[x, y]) / 3.0 >= seuil)

def passe(path, rangees, etiquette):
    im = Image.open(path).convert("RGB")
    print("%-11s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    for nom, (y0, y1) in rangees.items():
        bb, n = bouton(im, y0, y1)
        if bb is None:
            # bouton eteint ou absent : on cherche alors une boite « grise »
            print("    %-11s : AUCUN bord OR (seulement %d px or)" % (nom, n))
            continue
        x0, yy0, x1, yy1 = bb
        bord = med_rgb(im, x0 + 15, x1 - 15, yy0, yy0 + 2)
        rempl = med_rgb(im, x0 + 5, x0 + 14, yy0 + 5, yy1 - 5)
        enc = encre_libelle(im, x0 + 6, x1 - 6, yy0 + 4, yy1 - 4)
        print("    %-11s : bbox x=%4d..%4d y=%4d..%4d  L=%3d px img=%5.1f CSS  H=%3d px img=%5.1f CSS"
              % (nom, x0, x1, yy0, yy1, x1 - x0 + 1, (x1 - x0 + 1) / 3.6, yy1 - yy0 + 1, (yy1 - yy0 + 1) / 3.6))
        print("                  bord=%s  remplissage=%s  encre libelle=%d px (%d px or au total)"
              % (bord, rempl, enc, n))
    print()

REF = {"r1": (856, 960), "r2": (974, 1078), "r3": (1093, 1197), "r4 PARTI": (1212, 1316)}
CAP = {"r1": (877, 972), "r2": (987, 1083), "r3": (1098, 1193)}

print("=== REFERENCE ===")
for f, e in (("cadre-173.png", "ref 173"), ("cadre-174.png", "ref 174 (r1 achetee)"),
             ("cadre-175.png", "ref 175"), ("cadre-176.png", "ref 176 (r2 eteinte)")):
    passe(os.path.join(BASE, "reference", f), REF, e)

print("=== CAPTURES 1080x1920 ===")
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a"), ("E14b_Renseignement_1080x1920.png", "E14b (r1 achetee)"),
             ("E14c_Renseignement_1080x1920.png", "E14c"), ("E14d_Renseignement_1080x1920.png", "E14d (r2 eteinte)")):
    passe(os.path.join(BASE, "captures", f), CAP, e)

print("=== ETAT ETEINT — remplissage et bord mesures a la MEME boite (ref176 r2 vs E14d r2) ===")
ref = Image.open(os.path.join(BASE, "reference", "cadre-176.png")).convert("RGB")
cap = Image.open(os.path.join(BASE, "captures", "E14d_Renseignement_1080x1920.png")).convert("RGB")
print("ref176 taille=%s  E14d taille=%s" % (ref.size, cap.size))
# boite du bouton allume de la rangee 1, reportee sur la rangee 2 (meme x, y decale d'une rangee)
print("  ref176 r2 eteint : bord(haut)=%s  remplissage=%s" %
      (med_rgb(ref, 690, 950, 958, 961), med_rgb(ref, 695, 710, 966, 990)))
print("  ref176 r1 allume : bord(haut)=%s  remplissage=%s" %
      (med_rgb(ref, 690, 950, 845, 848), med_rgb(ref, 695, 710, 853, 877)))
print("  E14d   r2 eteint : bord(haut)=%s  remplissage=%s" %
      (med_rgb(cap, 700, 960, 1004, 1007), med_rgb(cap, 705, 720, 1012, 1036)))
print("  E14d   r1 allume : bord(haut)=%s  remplissage=%s" %
      (med_rgb(cap, 700, 960, 894, 897), med_rgb(cap, 705, 720, 902, 926)))
