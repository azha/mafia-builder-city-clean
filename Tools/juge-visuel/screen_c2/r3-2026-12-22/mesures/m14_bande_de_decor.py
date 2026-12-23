#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m14 — La bande de DÉCOR entre le chrome du haut et le panneau.

Le mandat n'exclut que le bandeau HUD et le dock. Le fond qu'on voit entre les deux est
perçu par le joueur : il reçoit donc une mesure, et non un avis à l'œil.

On prend la bande des 120 px (puis 240 px) qui précèdent IMMÉDIATEMENT le haut du cerne,
sur toute la largeur : même rapport au panneau dans les deux images, et franchement sous tout
élément de chrome (losange du jeu à y≈222, plaque du HUD de la maquette à y≈218).

Mesures : médiane, luminance moyenne, écart-type de la luminance (= y a-t-il une STRUCTURE,
donc des silhouettes peintes, ou un aplat ?), et part de pixels à plus de 8/255 de la médiane.

Contrôle positif : la médiane de la bande, attendue du même ordre (fond de nuit).
Contrôle négatif : une bande prise DANS le haut de la boîte .elast (aplat noir connu,
au-dessus de l'italique — la boîte est 2x plus courte en 1920) doit sortir avec un
écart-type quasi nul — si la bande de décor sort pareil, l'instrument ne voit pas de structure.
"""
import os
import sys

# --- chemins : rien d'absolu en dur (dépôt public). Voir ÉTAPE 0 de m1_reperes.py.
ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, *[os.pardir] * 5))
RECAP = os.path.join(RACINE, "Tools", "juge-visuel", "recapture-2026-12-23")
P_CAP2400 = os.path.join(RECAP, "E10_Filire_1080x2400.png")
P_CAP1920 = os.path.join(RECAP, "E10_Filire_1080x1920.png")
P_REF140 = (sys.argv[1] if len(sys.argv) > 1 else os.environ.get("REF140", ""))
if not os.path.exists(P_REF140):
    sys.exit("⛔ rendu du cadre 140 introuvable (argv[1] ou $REF140) — voir m1_reperes.py")

from PIL import Image

# (chemin, y du haut du cerne, dy du haut de .elast)
IMG = (("REF140", P_REF140, 452, 373),
       ("CAP2400", P_CAP2400, 522, 375),
       ("CAP1920", P_CAP1920, 421, 375))


def lum(c):
    return .2126 * c[0] + .7152 * c[1] + .0722 * c[2]


def stats(im, x0, y0, x1, y1):
    px = im.load()
    ls, cs = [], [[], [], []]
    for y in range(y0, y1, 2):
        for x in range(x0, x1, 2):
            p = px[x, y]
            ls.append(lum(p))
            for i in range(3):
                cs[i].append(p[i])
    ls.sort()
    moy = sum(ls) / len(ls)
    var = sum((v - moy) ** 2 for v in ls) / len(ls)
    med = tuple(sorted(c)[len(c) // 2] for c in cs)
    lmed = ls[len(ls) // 2]
    struct = sum(1 for v in ls if abs(v - lmed) > 8) / len(ls)
    return med, moy, var ** .5, 100 * struct, len(ls)


def main():
    for nom, p, cy0, ey in IMG:
        im = Image.open(p).convert("RGB")
        w = im.size[0]
        print(f"\n===== {nom} — {os.path.basename(p)} — {im.size[0]}x{im.size[1]} =====")
        for lib, h in (("bande de décor, 120 px avant le panneau", 120),
                       ("bande de décor, 240 px avant le panneau", 240)):
            med, moy, et, struct, n = stats(im, 0, cy0 - h, w, cy0)
            print(f"  {lib:42s} y {cy0-h}..{cy0}  médiane #%02x%02x%02x  "
                  % med + f"L moy {moy:5.2f}/255  écart-type {et:5.2f}  "
                  f"structure {struct:5.1f} %  ({n} px)")
        med, moy, et, struct, n = stats(im, 60, cy0 + ey + 10, w - 60, cy0 + ey + 120)
        print(f"  CONTRÔLE NÉGATIF (aplat .elast)              "
              f"médiane #%02x%02x%02x  " % med +
              f"L moy {moy:5.2f}/255  écart-type {et:5.2f}  structure {struct:5.1f} %")


if __name__ == "__main__":
    main()
