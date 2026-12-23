#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m10 — Le voile intérieur CYAN de la fenêtre de compteur, profil FIN sur toute la largeur.

CSS : `.fen{background:#0a0e16;box-shadow:inset 0 0 10px #7fd4d91f}` — un halo cyan qui
éclaire le POURTOUR, donc un centre relativement plus sombre. Ce qu'on voit à l'œil est le
centre sombre ; ce qu'on mesure est le PROFIL : un halo CSS est une rampe douce, un halo
rendu par une image 9-slice a une MARCHE.

Profil pris sur une rangée VIDE de texte : la bande entre le filet haut de la fenêtre et le
haut des chiffres (fen top +6 .. +22 px), fenêtre #1.

Contrôle positif : les deux profils partent du même filet #2a3648 et finissent sur le même
aplat de fond (#0a0e16 ± 6).
Contrôle négatif : le profil de la boîte .elast (sans halo cyan) doit être PLAT —
si celui de .fen l'est aussi, l'instrument ne voit pas le halo.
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

REF = (P_REF140, 21, 452, 1058, 2078, 227, 29, 340)
CAP = (P_CAP2400, 18, 522, 1061, 2133, 228, 28, 342)


def med(im, x0, y0, x1, y1):
    px = im.load()
    c = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            for i in range(3):
                c[i].append(p[i])
    return tuple(sorted(v)[len(v) // 2] for v in c)


def main():
    for nom, (p, cx0, cy0, cx1, cy1, fy, fx0, fx1) in (("REF", REF), ("CAP", CAP)):
        im = Image.open(p).convert("RGB")
        W = cx1 - cx0 + 1
        print(f"\n===== {nom} — {p.split('/')[-1]} — {im.size[0]}x{im.size[1]} =====")
        print(f"  fenêtre #1 : filet haut dy={fy}, filets latéraux dx={fx0}..{fx1} "
              f"(largeur {fx1-fx0+1} px = {100*(fx1-fx0+1)/W:.2f} % de W)")
        y0, y1 = cy0 + fy + 6, cy0 + fy + 22
        prof = []
        for k in range(0, fx1 - fx0 - 7, 8):
            x = cx0 + fx0 + 4 + k
            prof.append((k, med(im, x, y0, x + 8, y1)))
        print("  dx depuis le filet gauche -> couleur (canal B en gras mental) :")
        for i in range(0, len(prof), 4):
            bout = prof[i:i + 4]
            print("    " + "  ".join(f"{k:3d}:#%02x%02x%02x" % c for k, c in bout))
        b = [c[2] for _, c in prof]
        print(f"  canal B : min {min(b)}  max {max(b)}  amplitude {max(b)-min(b)}")
        # dérivée : une MARCHE donne un saut local fort, une rampe des pas réguliers
        d = [abs(b[i + 1] - b[i]) for i in range(len(b) - 1)]
        print(f"  |dB/dx| par pas de 8 px : {d}")
        print(f"  plus forte marche : {max(d)}/255 au pas {d.index(max(d))} "
              f"(dx≈{8*d.index(max(d))} px du filet)")
        # contrôle négatif : .elast, qui n'a PAS de halo cyan
        ey = {"REF": 373, "CAP": 375}[nom]
        pe = [med(im, cx0 + fx0 + 4 + k, cy0 + ey + 8, cx0 + fx0 + 12 + k, cy0 + ey + 24)
              for k in range(0, 200, 25)]
        be = [c[2] for c in pe]
        print(f"  CONTRÔLE NÉGATIF .elast (sans halo) canal B : {be} "
              f"amplitude {max(be)-min(be)}")


if __name__ == "__main__":
    main()
