#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m2 — Rythme vertical et boîtes internes du panneau .bln6.

Repères posés par m1 : cerne REF140 (21,452)-(1058,2078) ; CAP2400 (18,522)-(1061,2133).
Unité commune = LARGEUR DU CERNE (REF 1038 px, CAP 1044 px) ; toute distance est donnée en
px ET en % de cette largeur, seule unité comparable entre un gabarit 9:17,5 et un 9:20.

Détection : les boîtes internes (.enseigne .fen .elast .pann) portent toutes un filet
`1px solid #2a3648` ; le .cta6 un filet `1px solid #b08d3e`. On cherche les LIGNES dont une
grande part des pixels, à l'intérieur du cerne, est de l'une de ces deux encres.

Contrôle positif : la largeur du cerne (REF 1038 / CAP 1044, Δ 0,6 %) et la position du
filet d'or sous l'enseigne, tous deux attendus ÉGAUX.
Contrôle négatif : la ligne du .note6, attendue PRÉSENTE en jeu et ABSENTE en réf (ASSUMÉ Q2).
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

REF = P_REF140
CAP24 = P_CAP2400
CAP19 = P_CAP1920

CERNE = {"REF140": (21, 452, 1058, 2078),
         "CAP2400": (18, 522, 1061, 2133),
         "CAP1920": (18, 421, 1061, 1653)}

FILET = (42, 54, 72)   # #2a3648
ORR = (176, 141, 62)   # #b08d3e


def proche(px, cible, tol):
    return all(abs(px[i] - cible[i]) <= tol for i in range(3))


def lignes_filet(im, bb, cible, tol, part=0.55):
    x0, y0, x1, y1 = bb
    px = im.load()
    larg = x1 - x0 + 1
    out = []
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0, x1 + 1) if proche(px[x, y], cible, tol))
        if n >= part * larg:
            out.append((y, n / larg))
    return out


def grouper(ys, trou=3):
    g = []
    for y, f in ys:
        if g and y - g[-1][-1][0] <= trou:
            g[-1].append((y, f))
        else:
            g.append([(y, f)])
    return [(b[0][0], b[-1][0]) for b in g]


def main():
    for nom, p in (("REF140", REF), ("CAP2400", CAP24), ("CAP1920", CAP19)):
        im = Image.open(p).convert("RGB")
        print(f"\n===== {nom} — {p.split('/')[-1]} — {im.size[0]}x{im.size[1]} =====")
        bb = CERNE[nom]
        x0, y0, x1, y1 = bb
        W = x1 - x0 + 1
        H = y1 - y0 + 1
        print(f"  cerne : ({x0},{y0})-({x1},{y1})  W={W}  H={H}")
        # on sonde l'intérieur du cerne, 8 px en retrait, pour ne pas compter le cerne lui-même
        inner = (x0 + 30, y0 + 8, x1 - 30, y1 - 8)
        print("  -- filets #2a3648 (boîtes internes) --")
        for a, b in grouper(lignes_filet(im, inner, FILET, 26)):
            print(f"     y {a:5d}..{b:<5d}  dy_cerne={a-y0:5d}  = {100*(a-y0)/W:6.2f} % de W")
        print("  -- filets #b08d3e (règle sous l'enseigne, cadre du CTA) --")
        for a, b in grouper(lignes_filet(im, inner, ORR, 40)):
            print(f"     y {a:5d}..{b:<5d}  dy_cerne={a-y0:5d}  = {100*(a-y0)/W:6.2f} % de W")


if __name__ == "__main__":
    main()
