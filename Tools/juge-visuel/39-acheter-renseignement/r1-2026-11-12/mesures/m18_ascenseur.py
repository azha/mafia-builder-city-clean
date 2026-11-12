#!/usr/bin/env python3
# m18 — UNE PARTIE « EN TROP » ? L'ascenseur (barre de defilement) de la liste, absent de la maquette.
# Methode : colonne par colonne, a droite de la derniere rangee (x=1012..1045), on compte les y
#   ou la luminance depasse le fond du panneau ; une barre verticale = une colonne ou ce compte
#   couvre une grande partie de la hauteur de la liste.
# Controle positif : la MEME sonde sur la reference, dans la colonne homologue (x mappe), doit
#   rendre un compte quasi nul (la maquette n'a pas d'ascenseur).
# Controle negatif : la sonde sur une colonne au CENTRE de la liste (x=520), ou il n'y a pas de
#   barre verticale continue, doit aussi rendre un compte faible.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p): return sum(p) / 3.0

def sonde(path, xs, y0, y1, etiquette, seuil=24):
    im = Image.open(path).convert("RGB")
    px = im.load()
    H = y1 - y0
    print("%-18s <- %-34s taille=%s  (bande y=%d..%d, H=%d)" % (etiquette, os.path.basename(path), im.size, y0, y1, H))
    for x in xs:
        n = sum(1 for y in range(y0, y1) if lum(px[x, y]) > seuil)
        if n > 0.25 * H:
            ech = [px[x, y] for y in range(y0, y1) if lum(px[x, y]) > seuil]
            med = tuple(sorted(c)[len(c) // 2] for c in zip(*ech))
            print("    x=%4d : %4d/%4d y au-dessus du seuil (%.0f %%)  couleur mediane=%s  <-- BARRE VERTICALE"
                  % (x, n, H, 100.0 * n / H, med))
        else:
            print("    x=%4d : %4d/%4d (%.0f %%)" % (x, n, H, 100.0 * n / H))
    print()

print("=== CAPTURES 1080x1920 : a droite des rangees (les rangees s'arretent a x=1004) ===")
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a"), ("E14d_Renseignement_1080x1920.png", "E14d")):
    sonde(os.path.join(BASE, "captures", f), [1008, 1014, 1020, 1026, 1032, 1038], 875, 1240, e)

print("=== CONTROLE POSITIF : REFERENCE, colonnes homologues (rangees jusqu'a x=997) ===")
sonde(os.path.join(BASE, "reference", "cadre-173.png"), [1002, 1008, 1014, 1020, 1026, 1032], 854, 1317, "ref 173")

print("=== CAPTURES 1080x2400 ===")
sonde(os.path.join(BASE, "captures", "E14a_Renseignement_1080x2400.png"), [1008, 1014, 1020, 1026, 1032, 1038], 1086, 1700, "E14a 2400")

print("=== CONTROLE NEGATIF : colonne au centre de la liste ===")
sonde(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), [520], 875, 1240, "E14a centre")
sonde(os.path.join(BASE, "reference", "cadre-173.png"), [520], 854, 1317, "ref centre")
