#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m11 — Couche globale du PANNEAU (hors bandeau HUD et dock, hors périmètre de ce mandat) :
palette dominante quantifiée, luminance moyenne, densité d'encre.

Le panneau du jeu est plus court que le gabarit figé de la maquette (élastique) : on compare
donc des PARTS d'aire, pas des aires. La boîte .elast, vide dans cet état, pèse d'autant plus
qu'elle est haute — c'est pourquoi la part du noir n'est pas directement comparable et qu'on
donne aussi la palette SANS l'élastique.

Contrôle positif : la part d'or (#b08d3e / #f2c96b) et de cyan (#7fd4d9), les deux teintes
d'identité, attendues du même ordre.
Contrôle négatif : la part de noir profond, attendue DIFFÉRENTE (élastique plus court en jeu).
"""
import os
import sys

# --- chemins : rien d'absolu en dur (dépôt public). Le dépôt est déduit de __file__ ;
# --- le rendu de la RÉFÉRENCE est passé en argv[1] ou par la variable REF140.
# --- ÉTAPE 0, à faire une fois :
# ---   python3 Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 140 /tmp/cadre140.png 3.6
# ---   python3 Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 137 /tmp/cadre137.png 3.6
ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, *[os.pardir] * 5))
RECAP = os.path.join(RACINE, "Tools", "juge-visuel", "recapture-2026-12-23")
P_CAP2400 = os.path.join(RECAP, "E10_Filire_1080x2400.png")
P_CAP1920 = os.path.join(RECAP, "E10_Filire_1080x1920.png")
P_REF_COMMIT = os.path.join(RACINE, "Tools", "juge-visuel", "screen_c2",
                            "reference-1080x2102.png")
P_REF140 = (sys.argv[1] if len(sys.argv) > 1 else os.environ.get("REF140", ""))
P_REF137 = (sys.argv[2] if len(sys.argv) > 2 else os.environ.get("REF137", ""))
if not os.path.exists(P_REF140):
    sys.exit("⛔ rendu du cadre 140 introuvable — voir ÉTAPE 0 en tête de ce fichier "
             "(argv[1] ou $REF140)")

from PIL import Image

REF = (P_REF140, 21, 452, 1058, 2078, 373, 1159)
CAP = (P_CAP2400, 18, 522, 1061, 2133, 375, 1129)

FAMILLES = [
    ("or clair #f2c96b", (242, 201, 107), 60),
    ("or #b08d3e", (176, 141, 62), 50),
    ("cyan #7fd4d9", (127, 212, 217), 70),
    ("crème #eae0c8", (234, 224, 200), 60),
    ("gris chaud #b9ad92", (185, 173, 146), 45),
    ("gris froid #8a979c", (138, 151, 156), 40),
]


def lum(c):
    return .2126 * c[0] + .7152 * c[1] + .0722 * c[2]


def analyse(im, x0, y0, x1, y1):
    px = im.load()
    n = 0
    som = 0.0
    fam = [0] * len(FAMILLES)
    encre = 0
    for y in range(y0, y1 + 1, 2):
        for x in range(x0, x1 + 1, 2):
            c = px[x, y]
            n += 1
            l = lum(c)
            som += l
            if l > 60:
                encre += 1
            for i, (_, t, tol) in enumerate(FAMILLES):
                if max(abs(c[j] - t[j]) for j in range(3)) <= tol:
                    fam[i] += 1
                    break
    return n, som / n, encre, fam


def main():
    for nom, (p, cx0, cy0, cx1, cy1, ey0, ey1) in (("REF140", REF), ("CAP2400", CAP)):
        im = Image.open(p).convert("RGB")
        print(f"\n===== {nom} — {p.split('/')[-1]} — {im.size[0]}x{im.size[1]} =====")
        for lib, (a, b) in (("panneau entier", (cy0, cy1)),
                            ("panneau SANS l'élastique (haut)", (cy0, cy0 + ey0)),
                            ("panneau SANS l'élastique (bas)", (cy0 + ey1, cy1))):
            n, ml, encre, fam = analyse(im, cx0, a, cx1, b)
            print(f"  {lib:34s} {n:7d} px échantillonnés  luminance moyenne {ml:6.2f}/255  "
                  f"densité d'encre (L>60) {100*encre/n:5.2f} %")
            print("      " + "  ".join(f"{FAMILLES[i][0]}:{100*fam[i]/n:5.2f}%"
                                       for i in range(len(FAMILLES))))


if __name__ == "__main__":
    main()
