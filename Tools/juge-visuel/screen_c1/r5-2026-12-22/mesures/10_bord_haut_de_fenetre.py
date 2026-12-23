#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""10 — Le bord HAUT de la fenetre de liste, au pixel : rampe ou coupe nette ?

Enjeu : 08/09 ont montre une rampe de ~35 px en bas (voile) ; en haut la
transition parait abrupte. Une rampe d'un seul cote est une information pour
qui corrigera, pas une nuance.

Controle positif : la rampe du BAS doit ressortir ici (monotone sur ~35 px).
Controle negatif : si les deux bords avaient la meme rampe, la comparaison
ci-dessous serait plate — elle ne l'est pas.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
    "CAP1920b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x1920.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
}
HAUT = {"CAP2400b": 899, "CAP1920b": 798}


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== BORD HAUT, au pixel (x=90, fond de carte attendu = (13,22,34)) ==")
    for k, h in HAUT.items():
        px = ims[k].load()
        print(f"  {k} bord interieur haut = {h}")
        for d in range(16, 46):
            p = px[90, h + d]
            marq = "  <-- pleine valeur" if p[2] >= 32 else ""
            print(f"     +{d:2d}  y={h+d}  {p}{marq}")
        print()

    print("== CONTROLE POSITIF : la rampe du BAS, au pixel (CAP2400, bas = 1928) ==")
    px = ims["CAP2400"].load()
    for d in range(20, 66, 3):
        print(f"     -{d:2d}  y={1928-d}  {px[90, 1928-d]}")


if __name__ == "__main__":
    main()
