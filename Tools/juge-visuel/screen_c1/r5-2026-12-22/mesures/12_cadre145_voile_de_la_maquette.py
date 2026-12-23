#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""12 — DECOUVERTE de 11 : le cadre 145 (vocabulaire) est la SEULE reference dont
la liste est pleine, et son bas est assombri. Si la maquette y dessine un voile,
alors F1 a un homologue et cesse d'etre « sans temoin ».

On tranche : (a) la derniere carte du 145 est-elle COUPEE par le conteneur ?
(b) le bas du 145 porte-t-il une RAMPE (comme le jeu) ou un palier ?
(c) sur quelle hauteur, et a quelle attenuation ?
(d) du TEXTE y est-il eteint ?

Controle positif : la rampe du jeu (CAP2400) doit ressortir monotone sur ~35 px.
Controle negatif : REF125, liste vide, ne doit porter ni palier ni rampe.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF145": os.path.join(JV, "screen_c1", "reference-vocabulaire-1080x2102.png"),
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
}
BAS = {"REF145": 1769, "REF125": 1866, "CAP2400": 1928}


def encre_med(im, x0, y0, x1, y1, seuil):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1) if max(px[x, y]) > seuil]
    if not pts:
        return None, 0
    pts.sort(key=lambda p: -sum(p))
    c = pts[: max(1, len(pts) // 4)]
    return tuple(sorted(q[i] for q in c)[len(c) // 2] for i in range(3)), len(pts)


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:8s} {os.path.basename(p):38s} {im.size}")
    print()

    print("== (a)/(b)/(c) PROFIL DU BAS, au pixel, fond de carte a x=90 ==")
    for k in ("REF145", "CAP2400", "REF125"):
        px = ims[k].load()
        b = BAS[k]
        print(f"  {k} (bord interieur bas = {b})")
        ligne = []
        for d in range(0, 76, 4):
            ligne.append(f"-{d}:{px[90, b - d]}")
        print("     " + "  ".join(ligne))
    print()

    print("== (a) la derniere carte du 145 est-elle COUPEE ? bords a x=90 ==")
    px = ims["REF145"].load()
    ys = [y for y in range(1380, 1775)
          if px[90, y][2] > 40 and px[90, y][2] - px[90, y][0] > 3]
    out, prev = [], None
    for y in ys:
        if prev is None or y - prev > 2:
            out.append([y, y])
        else:
            out[-1][1] = y
        prev = y
    print("     bords detectes 1380..1775 :", [tuple(s) for s in out])
    print("     conteneur : 825..1772 (bord interieur bas 1769)")
    print("     -> si aucun bord bas de carte avant 1770, la carte est COUPEE")
    print()

    print("== (d) TEXTE eteint dans le bas du 145 ? ==")
    print("  Temoin a pleine valeur : 'ca retombe' (receding), hors du bas.")
    print("   'ca se deploie'  (y 1553..1578) :", encre_med(ims["REF145"], 380, 1553, 700, 1578, 90))
    print("   'ca retombe'     (y 1598..1623) :", encre_med(ims["REF145"], 380, 1598, 700, 1623, 90))
    print("   'ca traine'      (y 1644..1669) :", encre_med(ims["REF145"], 380, 1644, 700, 1669, 70))
    print("   'ca ne partira pas' (y 1689..1714) :", encre_med(ims["REF145"], 380, 1689, 700, 1714, 50))
    print("  (les deux dernieres lignes sont a", BAS["REF145"] - 1669, "et",
          BAS["REF145"] - 1714, "px du bord interieur bas)")
    print()

    print("== CONTROLE NEGATIF : REF125, liste a moitie vide ==")
    px = ims["REF125"].load()
    print("   fond sous la derniere breve, x=90 : y1600", px[90, 1600],
          " y1700", px[90, 1700], " y1800", px[90, 1800], " y1860", px[90, 1860])


if __name__ == "__main__":
    main()
