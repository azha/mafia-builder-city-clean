#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""09 — Le voile de bas de liste atteint-il du TEXTE SERVI, et le haut de la
fenetre porte-t-il le meme voile ?

Temoins a pleine valeur, mesures par 04 : nom de journal (242,201,107),
filet sous le nom (176,141,62), bord de carte (42,53,73).

Controle positif : la carte 1 (loin du bas) doit rendre ces trois valeurs.
Controle negatif : si le voile n'atteignait rien, la carte 4 les rendrait aussi.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP1920": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x1920.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
    "CAP1920b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x1920.png"),
}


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
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    im = ims["CAP2400"]
    px = im.load()
    print("== CAP2400 : carte 1 (pleine valeur) vs carte 4 (dans le voile) ==")
    print("  fenetre de liste : bord interieur bas = 1928")
    print("  carte 1 : bord haut 924 | nom 961..980 | filet 1001..1004")
    print("  carte 4 : bord haut 1825 | nom et filet attendus a +37 et +77")
    print("   nom carte 1 (y 961..981)   :", encre_med(im, 112, 961, 700, 981, 90),
          "  a", 1928 - 981, "px du bas")
    print("   nom carte 4 (y 1862..1882) :", encre_med(im, 112, 1862, 700, 1882, 60),
          "  a", 1928 - 1882, "px du bas")
    print("   filet carte 1 (y 1001..1005), x 200..900 :",
          encre_med(im, 200, 1001, 900, 1005, 90))
    print("   filet carte 4 (y 1902..1906), x 200..900 :",
          encre_med(im, 200, 1902, 900, 1906, 20))
    print("   'CE MATIN' carte 1 (y 968..983) :", encre_med(im, 840, 968, 975, 983, 90))
    print("   'CE MATIN' carte 4 (y 1869..1884):", encre_med(im, 840, 1869, 975, 1884, 60))
    print()

    print("== CAP1920 : la carte 2 est ENTIEREMENT dans la fenetre (1107..1422 < 1448) ==")
    px = ims["CAP1920"].load()
    print("   bord bas carte 1 (y 1089..1091, x=90) :",
          [px[90, y] for y in range(1089, 1092)], " a", 1448 - 1091, "px du bas")
    print("   bord bas carte 2 (y 1421..1423, x=90) :",
          [px[90, y] for y in range(1421, 1424)], " a", 1448 - 1423, "px du bas")
    print("   bord DROIT carte 2 (x=1000) a y=1380 / 1400 / 1418 :",
          px[1000, 1380], px[1000, 1400], px[1000, 1418])
    print("   bord DROIT carte 1 (x=1000) a y=1000 :", px[1000, 1000])
    print()

    print("== HAUT DE FENETRE : profil fin (le voile est-il symetrique ?) ==")
    for k, h in (("CAP2400b", 899), ("CAP1920b", 798)):
        px = ims[k].load()
        print(f"  {k} bord interieur haut = {h}")
        print("     " + " | ".join(f"+{d}:{px[90, h + d]}" for d in range(0, 46, 5)))
    print("  (rappel bas, CAP2400 : -27 px = efface, -62 px = pleine valeur)")
    print()

    print("== AUCUN GLYPHE A MOITIE DESSINE SOUS LE BORD DU CONTENEUR ==")
    for k, b in (("CAP2400", 1931), ("CAP1920", 1451), ("CAP2400b", 1931), ("CAP1920b", 1451)):
        px = ims[k].load()
        n = sum(1 for y in range(b + 1, b + 30) for x in range(60, 1020) if max(px[x, y]) > 45)
        print(f"  {k:9s} pixels > 45 sur 30 px sous le bord bas : {n}")


if __name__ == "__main__":
    main()
