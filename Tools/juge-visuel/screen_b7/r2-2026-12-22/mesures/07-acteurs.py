#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Capture Acteurs : couleurs des statuts et des silhouettes, ligne .parti (opacite .45),
boutons RENSEIGNEMENT par ligne. Aucune image de reference n'existe pour le cadre 133
(l'INDEX n'a rendu que 131 et 143) : on compare donc aux TOKENS de la source HTML/CSS.
Controle positif : .ac b doit etre #eae0c8 (234,224,200), comme la reference l'emploie
                   deja pour .pann b, que la capture Pistes rend EXACTEMENT.
Controle negatif : la ligne .parti doit sortir NETTEMENT plus sombre (opacite .45)."""
import os
ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, "..", "..", "..", "..", ".."))
from PIL import Image

CAP = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22/E12_Dossier_Acteurs_1080x2400.png")
im = Image.open(CAP).convert("RGB")
print("== %s  taille=%s" % (CAP.split("/")[-1], im.size))
px = im.load()


def lum(c):
    return (c[0] * 299 + c[1] * 587 + c[2] * 114) / 1000.0


def coeur(x0, x1, y0, y1, part=0.85):
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    lmax = max(lum(c) for c in pts)
    lmin = min(lum(c) for c in pts)
    enc = [c for c in pts if lum(c) >= lmin + part * (lmax - lmin)]
    v = [sorted(c[i] for c in enc) for i in range(3)]
    return tuple(v[i][len(v[i]) // 2] for i in range(3)), len(enc)


def bbox_ligne(y0, y1):
    """bornes verticales de la boite .ac : bord #2a3648 sur la colonne x=90"""
    out = []
    for y in range(y0, y1):
        c = px[90, y]
        if abs(c[0] - 42) < 22 and abs(c[1] - 54) < 22 and abs(c[2] - 72) < 26:
            out.append(y)
    return out


TOKENS = {"il tient": (125, 179, 106), "il a peur": (255, 158, 61),
          "injoignable": (138, 151, 156), "parti": (255, 90, 77),
          ".ac b": (234, 224, 200), ".ac span": (122, 131, 141)}
print("tokens de la maquette (cadre 133) :", TOKENS)
print()

LIGNES = [("Avocat / il tient", 940, 1035, 560, 700),
          ("Greffier / il a peur", 1060, 1155, 540, 700),
          ("Greffier / injoignable", 1180, 1275, 500, 700),
          ("Avocat / parti (opacite .45)", 1300, 1395, 870, 990)]
for nom, ya, yb, sx0, sx1 in LIGNES:
    nomc, n1 = coeur(190, 420, ya + 8, ya + 48)
    refc, n2 = coeur(190, 420, ya + 52, ya + 86)
    stc, n3 = coeur(sx0, sx1, ya + 20, ya + 60)
    silc, n4 = coeur(118, 162, ya + 12, ya + 60)
    print("  %-30s nom=%s  ref=%s  statut=%s  silhouette=%s"
          % (nom, nomc, refc, stc, silc))

print()
print("Boutons RENSEIGNEMENT (3 premieres lignes) : bord et texte")
for nom, ya, yb, a, b in LIGNES[:3]:
    bord = px[712, ya + 45]
    txt, n = coeur(730, 950, ya + 30, ya + 62)
    print("  %-30s bord=%s  texte=%s" % (nom, bord, txt))
bord4 = [x for x in range(700, 990) if abs(px[x, 1345][0]-42) < 20 and abs(px[x, 1345][2]-73) < 22]
print("  4e ligne (parti) : colonnes de bord #2a3648 entre x=700 et 990 :", bord4,
      "-> bouton", "ABSENT" if not bord4 else "PRESENT")

print()
print("Fond .elast sous les lignes (mediane 500x40) :",
      coeur(200, 700, 1450, 1470, 0.0)[0])
