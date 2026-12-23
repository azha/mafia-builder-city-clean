#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m13 — La hauteur du « 00 » est-elle de l'ENCRE ou du HALO ?

m7 trouvait 39 px (réf) contre 41 px (jeu) avec un seuil de luminance de 26 au-dessus du fond.
Or `.fen b` porte `text-shadow:0 0 8px #7fd4d999` : à seuil bas, le halo compte comme encre, et
un halo un peu plus fort gonfle la « hauteur de capitale » sans qu'aucun glyphe n'ait changé.
On balaie donc le SEUIL de 10 à 110 et on regarde où les deux courbes se rejoignent.

Contrôle positif : la LARGEUR d'encre du « 00 » de la fenêtre #1, attendue stable à tout
seuil (les glyphes, eux, n'ont pas bougé).
Contrôle négatif : la hauteur du libellé « ÉTAPES », sans `text-shadow`, doit être
INSENSIBLE au seuil dans les deux images — si elle bouge autant que le « 00 », le balayage
mesure autre chose que le halo.
"""
import os
import sys

# --- chemins : rien d'absolu en dur (dépôt public). Voir ÉTAPE 0 de m1_reperes.py.
ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, *[os.pardir] * 5))
P_CAP2400 = os.path.join(RACINE, "Tools", "juge-visuel", "recapture-2026-12-23",
                         "E10_Filire_1080x2400.png")
P_REF140 = (sys.argv[1] if len(sys.argv) > 1 else os.environ.get("REF140", ""))
if not os.path.exists(P_REF140):
    sys.exit("⛔ rendu du cadre 140 introuvable (argv[1] ou $REF140) — voir m1_reperes.py")

from PIL import Image

# (chemin, cerne x0, y0, x1 ; dy du « 00 », dy du libellé)
REF = (P_REF140, 21, 452, 1058, (240, 300), (300, 330))
CAP = (P_CAP2400, 18, 522, 1061, (240, 300), (300, 330))


def lum(c):
    return .2126 * c[0] + .7152 * c[1] + .0722 * c[2]


def boite(im, cx0, cy0, cx1, dy0, dy1, seuil, dx0=100, dx1=290):
    """dx 100..290 : À L'INTÉRIEUR de la fenêtre #1 (filets à dx 29 et 340).
    ⚠️ CORRECTION du 23/12 : la 1re version balayait toute la largeur du panneau. Les filets
    verticaux des fenêtres (luminance ~52 sur un fond ~15) passaient alors le seuil sur CHAQUE
    rangée, et la « hauteur d'encre » valait la hauteur de la bande (60 et 30) sous le seuil
    ~35. Le prétendu contrôle négatif mesurait le filet, pas le libellé."""
    px = im.load()
    x0, x1 = cx0 + dx0, cx0 + dx1
    pts = []
    for y in range(cy0 + dy0, cy0 + dy1):
        row = [lum(px[x, y]) for x in range(x0, x1)]
        fond = sorted(row)[len(row) // 2]
        for i, v in enumerate(row):
            if v - fond > seuil:
                pts.append((x0 + i, y))
    if not pts:
        return None
    ys = [p[1] for p in pts]
    xs = [p[0] for p in pts]
    return max(ys) - min(ys) + 1, max(xs) - min(xs) + 1


def main():
    ims = {}
    for nom, t in (("REF", REF), ("CAP", CAP)):
        im = Image.open(t[0]).convert("RGB")
        print(f"  ouvre {os.path.basename(t[0]):34s} {im.size[0]}x{im.size[1]}")
        ims[nom] = (im, t)
    W = {"REF": 1038, "CAP": 1044}

    print("\n===== « 00 » (avec text-shadow) — hauteur d'encre selon le seuil =====")
    print("  seuil   RÉF h   JEU h   Δ h     RÉF larg   JEU larg   Δ larg (% de W)")
    for s in (10, 20, 26, 35, 50, 70, 90, 110):
        r = boite(*(ims["REF"][0],), *ims["REF"][1][1:4], *ims["REF"][1][4], s)
        c = boite(*(ims["CAP"][0],), *ims["CAP"][1][1:4], *ims["CAP"][1][4], s)
        dl = 100 * c[1] / W["CAP"] - 100 * r[1] / W["REF"]
        print(f"  {s:5d}   {r[0]:5d}   {c[0]:5d}   {c[0]-r[0]:+4d}    "
              f"{100*r[1]/W['REF']:7.2f} %  {100*c[1]/W['CAP']:7.2f} %   {dl:+6.2f}")

    print("\n===== CONTRÔLE NÉGATIF : « ÉTAPES / PROPRES / ÉCARTS » (sans text-shadow) =====")
    print("  seuil   RÉF h   JEU h   Δ h")
    for s in (10, 20, 26, 35, 50, 70):
        r = boite(*(ims["REF"][0],), *ims["REF"][1][1:4], *ims["REF"][1][5], s)
        c = boite(*(ims["CAP"][0],), *ims["CAP"][1][1:4], *ims["CAP"][1][5], s)
        print(f"  {s:5d}   {r[0]:5d}   {c[0]:5d}   {c[0]-r[0]:+4d}")


if __name__ == "__main__":
    main()
