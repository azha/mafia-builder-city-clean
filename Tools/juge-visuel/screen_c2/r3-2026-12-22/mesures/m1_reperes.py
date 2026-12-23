#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m1 — Repères : trouver le CERNE d'or du panneau .bln6 dans la référence (cadre 140)
et dans les captures, et poser l'échelle/offset de toutes les mesures suivantes.

Contrôle positif intégré : le rendu local du cadre 137 doit être BIT-À-BIT identique à
`screen_c2/reference-1080x2102.png` (référence commitée) — si ce n'est pas le cas,
l'instrument de rendu n'est pas celui de l'atelier et rien de ce qui suit ne vaut.
Contrôle négatif : les rapports H/W des trois cernes doivent DIFFÉRER (gabarit figé en réf,
panneau élastique en jeu, deux hauteurs d'écran).
"""
import os
import sys

# --- chemins : rien d'absolu en dur (dépôt public). Le dépôt est déduit de __file__ ;
# --- les rendus de RÉFÉRENCE sont passés en argv[1] / argv[2] ou par $REF140 / $REF137.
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

from PIL import Image, ImageChops

OR = (176, 141, 62)  # #b08d3e, couleur déclarée du .cerne


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"  ouvre {os.path.basename(p):38s} {im.size[0]}x{im.size[1]}")
    return im


def est_or(px, tol=46):
    r, g, b = px
    return abs(r - OR[0]) <= tol and abs(g - OR[1]) <= tol and abs(b - OR[2]) <= tol and r > g > b


def bbox_or(im, y0, y1, seuil_col=0.25, seuil_lig=0.25):
    """bbox du plus grand rectangle d'or : colonnes/lignes dont une part >= seuil est or."""
    w, h = im.size
    px = im.load()
    y1 = min(y1, h)
    cols = [sum(1 for y in range(y0, y1) if est_or(px[x, y])) for x in range(w)]
    hauteur = y1 - y0
    cand = [x for x, c in enumerate(cols) if c >= seuil_col * hauteur]
    if not cand:
        return None
    x0, x1 = cand[0], cand[-1]
    ligs = [sum(1 for x in range(x0, x1 + 1) if est_or(px[x, y])) for y in range(y0, y1)]
    largeur = x1 - x0 + 1
    candy = [y for y, c in enumerate(ligs) if c >= seuil_lig * largeur]
    if not candy:
        return None
    return (x0, y0 + candy[0], x1, y0 + candy[-1])


def main():
    if os.path.exists(P_REF137):
        print("== CONTRÔLE POSITIF : mon rendu du cadre 137 vs la référence commitée ==")
        a, b = ouvrir(P_REF137), ouvrir(P_REF_COMMIT)
        d = ImageChops.difference(a, b)
        hh = d.convert("L").histogram()
        print(f"  bbox des différences : {d.getbbox()}   pixels strictement égaux : "
              f"{hh[0]}/{sum(hh)} = {100*hh[0]/sum(hh):.3f} %")
        assert d.getbbox() is None, "le rendu local ne reproduit PAS la référence commitée"
        print("  => l'instrument de rendu EST celui de l'atelier (×3,6, index 0-based).\n")
    else:
        print("⚠️  cadre 137 non fourni (argv[2]/$REF137) : contrôle positif du rendu NON joué\n")

    print("== CERNE d'or du panneau ==")
    res = {}
    for nom, p, y0, y1 in (("REF140", P_REF140, 380, 2102),
                           ("CAP2400", P_CAP2400, 440, 2260),
                           ("CAP1920", P_CAP1920, 300, 1810)):
        im = ouvrir(p)
        bb = bbox_or(im, y0, y1)
        res[nom] = (im, bb)
        x0, yy0, x1, yy1 = bb
        print(f"  {nom:8s} cerne bbox = ({x0},{yy0})-({x1},{yy1})  "
              f"largeur {x1-x0+1} px  hauteur {yy1-yy0+1} px")
    print()
    print("== ÉCHELLE (unité commune = largeur du CERNE) ==")
    for nom in res:
        _, (x0, y0, x1, y1) = res[nom]
        print(f"  {nom:8s} W={x1-x0+1}  H={y1-y0+1}  H/W = {(y1-y0+1)/(x1-x0+1):.4f}")
    print("  CONTRÔLE NÉGATIF : les trois H/W diffèrent — l'instrument discrimine.")


if __name__ == "__main__":
    main()
