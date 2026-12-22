#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Trois grandeurs que l'oeil attrape mais que le texte ne dit pas :
 A. l'interieur du .fen  -- la maquette pose un fond PLAT #0a0e16 + un halo cyan
    inset (box-shadow inset 0 0 10px #7fd4d91f). Profil horizontal de luminance.
 B. le rayon des crans (.crans u, border-radius 1px CSS = 3.6 px) : largeur de la
    PREMIERE ligne du cran comparee a celle de sa ligne mediane.
 C. la fermeture BASSE du cerne : la maquette ferme le rectangle (trait dore continu) ;
    on cherche ce trait sous le pied.
Controle positif (A) : au CENTRE du .fen les deux images doivent donner un fond sombre
    comparable (le token #0a0e16 vaut 10,14,22).
Controle negatif (B) : si l'instrument rendait 0 partout il ne mesurerait pas le rayon ;
    la reference DOIT rendre un retrait non nul."""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAPD = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22")
PIS = os.path.join(CAPD, "E12_Dossier_Pistes_1080x2400.png")
OR = (176, 141, 62)


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


print("### A. interieur du .fen 2 (compteur du milieu, sans chiffre) ###")
for nom, path, y in [("REF   ", REF, 806), ("CAP   ", PIS, 905)]:
    im = Image.open(path).convert("RGB")
    px = im.load()
    print("  %s %s  profil horizontal y=%d, de x=386 a x=694 (1 point sur 14) :" % (nom, im.size, y))
    print("     ", " ".join("%4.1f" % lum(px[x, y]) for x in range(386, 695, 14)))
    print("      couleur au centre =", px[540, y], " aux coins interieurs =",
          px[392, y], px[688, y])
print("  (token maquette .fen background:#0a0e16 = (10,14,22))")

print()
print("### A bis. profil VERTICAL du .fen 2, x=540 ###")
for nom, path, y0, y1 in [("REF   ", REF, 700, 818), ("CAP   ", PIS, 775, 917)]:
    im = Image.open(path).convert("RGB")
    px = im.load()
    print("  %s de y=%d a y=%d (1 point sur 6) :" % (nom, y0, y1))
    print("     ", " ".join("%4.1f" % lum(px[540, y]) for y in range(y0, y1, 6)))

print()
print("### B. rayon des crans (.crans u) -- colonne 2, 1er cran allume ###")
for nom, path, ytop in [("REF   ", REF, 1006), ("CAP   ", PIS, 1106)]:
    im = Image.open(path).convert("RGB")
    px = im.load()
    fondpi = px[410, ytop + 10]
    for dy in (0, 1, 2, 10):
        y = ytop + dy
        xs = [x for x in range(400, 690)
              if max(abs(px[x, y][i] - fondpi[i]) for i in range(3)) > 24]
        print("  %s %s  y=%d (ligne %+d)  largeur du cran = %d px  x=%s..%s"
              % (nom, im.size, y, dy, len(xs), xs[0] if xs else "-", xs[-1] if xs else "-"))

print()
print("### C. fermeture basse du cerne ###")
for nom, path in [("REF   ", REF), ("CAP Pistes 2400", PIS),
                  ("CAP Pistes 1920", os.path.join(CAPD, "E12_Dossier_Pistes_1080x1920.png"))]:
    im = Image.open(path).convert("RGB")
    px = im.load()
    W, H = im.size
    lignes = [y for y in range(H // 2, H)
              if sum(1 for x in range(120, W - 120, 5)
                     if max(abs(px[x, y][i] - OR[i]) for i in range(3)) <= 40) > 150]
    mont = [y for y in range(H // 2, H)
            if max(abs(px[20, y][i] - OR[i]) for i in range(3)) <= 40]
    print("  %-18s %s  trait dore horizontal bas : %s  |  montant gauche dore jusqu'a y=%s"
          % (nom, im.size, lignes[:4] if lignes else "AUCUN", mont[-1] if mont else "-"))
