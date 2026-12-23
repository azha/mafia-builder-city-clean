#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Contrastes WCAG mesures sur l'art reel, ornement en trop du chrome, hauteurs des .fen.
Controle positif : le contraste du titre .enseigne b (#f2c96b sur #0b111b) doit depasser
                   largement 4,5:1 dans les DEUX images -- une grandeur connue pour passer.
Controle negatif : la ligne .parti (opacite .45) doit tomber SOUS 3:1 dans la capture."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
D = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/")
PIS = D + "E12_Dossier_Pistes_1080x2400.png"
ACT = D + "E12_Dossier_Acteurs_1080x2400.png"
VID = D + "E12_Dossier_Vide_1080x2400.png"


def lin(v):
    v /= 255.0
    return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4


def Y(c):
    return 0.2126 * lin(c[0]) + 0.7152 * lin(c[1]) + 0.0722 * lin(c[2])


def ratio(a, b):
    ya, yb = Y(a), Y(b)
    hi, lo = max(ya, yb), min(ya, yb)
    return (hi + 0.05) / (lo + 0.05)


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


def coeur(px, x0, x1, y0, y1, part=0.82):
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    lmax, lmin = max(lum(c) for c in pts), min(lum(c) for c in pts)
    enc = [c for c in pts if lum(c) >= lmin + part * (lmax - lmin)]
    v = [sorted(c[i] for c in enc) for i in range(3)]
    return tuple(v[i][len(v[i]) // 2] for i in range(3))


def fond(px, x0, x1, y0, y1):
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    v = [sorted(c[i] for c in pts) for i in range(3)]
    return tuple(v[i][len(v[i]) // 4] for i in range(3))   # quartile bas = fond


CAS = [
    ("REF   .enseigne b  'Le dossier'", REF, (305, 350, 516, 560), (120, 300, 500, 512)),
    ("CAP   .enseigne b  'Le dossier'", PIS, (313, 350, 587, 632), (120, 300, 570, 582)),
    ("REF   .cta6 ALLUME", REF, (240, 836, 1935, 1958), (240, 836, 1912, 1928)),
    ("CAP   .cta6 ETEINT", PIS, (240, 838, 1989, 2012), (240, 838, 1963, 1980)),
    ("CAP   .note6 'le prix n est pas servi'", PIS, (650, 925, 2076, 2098), (300, 600, 2110, 2130)),
    ("CAP   .pi i 'LA COMPTABILITE'", PIS, (116, 336, 1005, 1023), (116, 336, 1040, 1060)),
    ("REF   .pi i 'LA COMPTABILITE'", REF, (118, 337, 905, 923), (118, 337, 940, 958)),
    ("CAP   .pi .cle 'pas encore sur la table'", PIS, (121, 331, 1250, 1268), (121, 331, 1275, 1290)),
    ("CAP   acteur .st 'IL TIENT'", ACT, (560, 700, 960, 1000), (560, 700, 1010, 1025)),
    ("CAP   acteur .parti 'PARTI'", ACT, (880, 980, 1330, 1360), (700, 860, 1330, 1360)),
    ("CAP   acteur .parti nom 'Avocat'", ACT, (190, 310, 1312, 1348), (700, 860, 1330, 1360)),
    ("CAP   bouton RENSEIGNEMENT (eteint)", ACT, (735, 945, 970, 1000), (735, 945, 1010, 1022)),
    ("CAP   Vide  texte .rien", VID, (170, 910, 1285, 1320), (170, 910, 1180, 1220)),
]
print("### CONTRASTES (art reel, fg = coeur des glyphes, bg = quartile bas du voisinage) ###")
for nom, path, (x0, x1, y0, y1), (bx0, bx1, by0, by1) in CAS:
    im = Image.open(path).convert("RGB")
    px = im.load()
    fg = coeur(px, x0, x1, y0, y1)
    bg = fond(px, bx0, bx1, by0, by1)
    print("  %-42s [%s] fg=%-16s bg=%-16s  %.2f:1"
          % (nom, im.size, fg, bg, ratio(fg, bg)))

print()
print("### ORNEMENT EN TROP DU CHROME (barre haute) ###")
for nom, path in [("REF", REF), ("CAP Pistes", PIS)]:
    im = Image.open(path).convert("RGB")
    px = im.load()
    pts = [(x, y) for y in range(40, 120) for x in range(0, 140)
           if lum(px[x, y]) > 55 and abs(px[x, y][0] - px[x, y][2]) < 26]
    print("  %-12s %s  pixels gris clairs dans (0..140, 40..120) : n=%d  bbox=%s"
          % (nom, im.size, len(pts),
             (min(p[0] for p in pts), min(p[1] for p in pts),
              max(p[0] for p in pts), max(p[1] for p in pts)) if pts else None))

print()
print("### HAUTEUR DES .fen (compteurs) ###")
for nom, path, x, y0, y1 in [("REF", REF, 50, 690, 830), ("CAP Pistes", PIS, 50, 760, 930),
                             ("CAP Acteurs", ACT, 50, 730, 900), ("CAP Vide", VID, 50, 730, 900)]:
    im = Image.open(path).convert("RGB")
    px = im.load()
    ys = [y for y in range(y0, y1)
          if max(abs(px[x, y][i] - (42, 54, 72)[i]) for i in range(3)) <= 26
          or max(abs(px[x, y][i] - (176, 141, 62)[i]) for i in range(3)) <= 26]
    print("  %-12s %s  fen1 bords y=%s..%s  hauteur=%d px (%.2f CSS)"
          % (nom, im.size, ys[0], ys[-1], ys[-1] - ys[0] + 1, (ys[-1] - ys[0] + 1) / 3.6))
