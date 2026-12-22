#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""13 — CONTRE-EXPERTISE de 11/12 : ou finit vraiment le conteneur de liste du
cadre 145, et la carte « la phase » y est-elle COUPEE ?

11 avait pris r[-1] au balayage x=70 comme bord bas du conteneur (1770..1772).
Objection : ce pourrait etre le HAUT du bloc « POURQUOI TOUS LES CRANS », et le
vrai bord du conteneur serait 1734..1736 — auquel cas la carte EST coupee, et
F1/F2 ont un temoin.

Test decisif : l'ETENDUE EN X des traits candidats.
  conteneur de liste  -> x 50..1029   (comme la plaque et les tuiles)
  carte               -> x 82..997
Controle positif : au cadre 125, le conteneur (1867..1869) doit mesurer 50..1029
et une carte (854..856) doit mesurer 82..997. L'instrument doit les distinguer.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF145": os.path.join(JV, "screen_c1", "reference-vocabulaire-1080x2102.png"),
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
}


def runs(vals, tol=2):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def etendue_x(im, y, seuil=38):
    px = im.load()
    xs = [x for x in range(20, 1060)
          if px[x, y][2] > seuil and px[x, y][2] - px[x, y][0] > 3]
    r = runs(xs, 4)
    return (r[0][0], r[-1][1], r[-1][1] - r[0][0] + 1, len(r)) if r else None


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:7s} {os.path.basename(p):38s} {im.size}")
    print()

    print("== CONTROLE POSITIF : l'instrument distingue conteneur et carte (cadre 125) ==")
    for y, quoi in ((826, "haut du conteneur (attendu 50..1029)"),
                    (1868, "bas du conteneur (attendu 50..1029)"),
                    (855, "haut d'une carte   (attendu 82..997)"),
                    (1186, "bas d'une carte    (attendu 82..997)")):
        print(f"  y={y}  {quoi:38s} -> x0..x1, largeur, nb_segments = {etendue_x(ims['REF125'], y)}")
    print()

    print("== LE CADRE 145 : etendue en x de chaque trait candidat ==")
    for y in (826, 1384, 1405, 1735, 1771):
        print(f"  y={y}  -> {etendue_x(ims['REF145'], y)}")
    print()

    print("== Tous les traits a x=70 entre 1650 et 1850 (cadre 145) ==")
    px = ims["REF145"].load()
    ys = [y for y in range(1650, 1850) if px[70, y][2] > 38 and px[70, y][2] - px[70, y][0] > 3]
    print("  ", runs(ys))
    print("== Tous les traits a x=90 entre 1650 et 1850 (cadre 145) ==")
    ys = [y for y in range(1650, 1850) if px[90, y][2] > 38 and px[90, y][2] - px[90, y][0] > 3]
    print("  ", runs(ys))
    print()

    print("== Fond du CONTENEUR entre deux cartes du 145 (x=90, y 1390..1400) ==")
    pts = [px[90, y] for y in range(1390, 1401)]
    print("  ", pts[:6], "...")
    print("  (a comparer au (14,19,22) que 12 a trouve sous y=1737,")
    print("   et au (17,24,35) du fond de CARTE)")
    print()

    print("== La carte 'la phase' est-elle coupee ? texte de sa derniere ligne ==")
    print("  'permanent / ca ne partira pas' : encre a y 1689..1714 (cf. 12) ;")
    print("  bord candidat a 1734..1736 -> la ligne finit", 1734 - 1714, "px au-dessus.")
    for y in (1725, 1730, 1733, 1735, 1737, 1740, 1745, 1760, 1768):
        print(f"     y={y}  x=90 {px[90, y]}   x=540 {px[540, y]}   x=1022 {px[1022, y]}")


if __name__ == "__main__":
    main()
