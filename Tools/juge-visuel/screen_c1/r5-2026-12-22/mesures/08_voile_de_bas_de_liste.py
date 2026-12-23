#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""08 — Le VOILE au bas (et au haut ?) de la fenetre de liste.

Decouvert par sonde : au 1080x1920 le bord bas de la carte 2 tombe a y=1422,
DANS la fenetre (bord du conteneur a 1449), mais il y est rendu (14,16,18) au
lieu de la valeur pleine. Le fond de carte et son bord droit s'eteignent de
facon monotone sur ~42 px. On mesure : le profil du voile, et surtout si du
TEXTE SERVI est eteint par lui.

Temoin de pleine valeur : le MEME bord de carte, le MEME quartier, rendus loin
du bas de la fenetre (carte 1, et la meme carte au 1080x2400).

Controle positif : hors du voile, bord de carte = (40,51,70) et fond = (13,21,33)
aux deux resolutions.
Controle negatif : la reference ne deborde pas -> aucun voile a mesurer chez elle
(on le dit, on ne l'invente pas).
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP1920": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x1920.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
    "CAP1920b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x1920.png"),
}
# bord bas de la fenetre de liste (bord interieur du conteneur)
BAS = {"CAP2400": 1928, "CAP1920": 1448, "CAP2400b": 1928, "CAP1920b": 1448}
HAUT = {"CAP2400": 899, "CAP1920": 798, "CAP2400b": 899, "CAP1920b": 798}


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

    print("== CONTROLE POSITIF : fond et bord droit de carte LOIN du bas ==")
    for k, y in (("CAP2400", 1100), ("CAP1920", 1000), ("REF125", 1100)):
        px = ims[k].load()
        print(f"  {k:8s} y={y}  fond(x=90)={px[90, y]}  bord_droit="
              f"{px[1000, y] if k != 'REF125' else px[996, y]}")
    print()

    print("== PROFIL DU VOILE : fond de carte (x=90) en remontant depuis le bas ==")
    for k in ("CAP2400", "CAP1920"):
        px = ims[k].load()
        b = BAS[k]
        print(f"  {k} (bord interieur bas = {b})")
        for d in (0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 60, 80):
            y = b - d
            print(f"     -{d:3d} px -> y={y}  {px[90, y]}")
    print()

    print("== PROFIL EN HAUT DE FENETRE : y a-t-il un voile symetrique ? ==")
    for k in ("CAP2400b", "CAP1920b"):
        px = ims[k].load()
        h = HAUT[k]
        print(f"  {k} (bord interieur haut = {h})")
        for d in (0, 5, 10, 15, 20, 25, 30, 40, 50):
            y = h + d
            print(f"     +{d:3d} px -> y={y}  {px[90, y]}")
    print()

    print("== TEXTE SERVI ETEINT PAR LE VOILE ? ==")
    print("  Temoin : quartier 'Place des Comptes' de la carte 2.")
    print("   au 2400 (loin du bas, y 1471..1489) :",
          encre_med(ims["CAP2400"], 112, 1468, 500, 1492, 70))
    print("   au 1920 (dans le voile, y ~1371..1389) :",
          encre_med(ims["CAP1920"], 112, 1366, 500, 1394, 60))
    print("  Reference, meme classe de texte (quartier de carte) :",
          encre_med(ims["REF125"], 112, 1060, 400, 1090, 70))
    print()
    print("  Temoin 2 : le TITRE de la carte 2, 3e ligne 'bruyant'.")
    print("   au 2400 (y ~1425..1455) :", encre_med(ims["CAP2400"], 112, 1420, 500, 1460, 90))
    print("   au 1920 (y ~1325..1355) :", encre_med(ims["CAP1920"], 112, 1320, 500, 1360, 90))
    print()

    print("== OU COMMENCE LE VOILE : derniere ligne a pleine valeur (fond de carte) ==")
    for k in ("CAP2400", "CAP1920"):
        px = ims[k].load()
        b = BAS[k]
        plein = None
        for d in range(0, 120):
            y = b - d
            p = px[90, y]
            if p[2] >= 32:          # (13,21,33) = fond de carte a pleine valeur
                plein = d
                break
        print(f"  {k:8s} pleine valeur retrouvee a -{plein} px du bord bas "
              f"=> voile sur ~{plein} px")
    print()

    print("== REFERENCE : la maquette deborde-t-elle ? (sinon : aucun homologue) ==")
    px = ims["REF125"].load()
    print("  REF125 conteneur 828..1866 ; derniere breve finit a 1529 ; "
          "fond sous elle (x=90) :", px[90, 1700], px[90, 1800], px[90, 1860])
    print("  => la liste de la maquette n'est jamais pleine : le voile n'a PAS d'homologue.")


if __name__ == "__main__":
    main()
