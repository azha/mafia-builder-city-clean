#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m5 — Les VOILES intérieurs (box-shadow inset) : .pann, .elast, .fen.

La CSS déclare trois voiles intérieurs :
  .pann  box-shadow: inset 0 0 18px #00000066   (noir, 18 CSS = 64,8 px à ×3,6)
  .elast box-shadow: inset 0 0 22px #00000099   (noir, 22 CSS = 79,2 px)
  .fen   box-shadow: inset 0 0 10px #7fd4d91f   (CYAN, 10 CSS = 36 px)
On ne lit pas un alpha : on profile le PIXEL RÉSULTANT depuis le filet vers l'intérieur,
sur une rangée VIDE de texte, et on compare réf / jeu.

Contrôle positif : le profil part du filet #2a3648 dans les deux images (même encre).
Contrôle négatif : le .fen porte un voile CYAN et le .pann un voile NOIR — les deux profils
doivent partir dans des sens OPPOSÉS en réf ; sinon le profil ne mesure rien.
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

REF = (P_REF140, 21, 452, 1058, 2078)
CAP = (P_CAP2400, 18, 522, 1061, 2133)

# dy du filet HAUT de la boîte, depuis le haut du cerne (m2)
PANN = {"REF": 1195, "CAP": 1165}
ELAST = {"REF": 373, "CAP": 375}
FEN = {"REF": 227, "CAP": 228}
# filet droit de la boîte, dx depuis le cerne gauche (m3)
XD = {"REF": 1006, "CAP": 1012}
XG = {"REF": 29, "CAP": 28}


def med(im, x0, y0, x1, y1):
    px = im.load()
    c = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            for i in range(3):
                c[i].append(p[i])
    return tuple(sorted(v)[len(v) // 2] for v in c)


def profil_h(im, cx0, cy0, dy, dyh, xd, vers_gauche, n, pas):
    """profil depuis le filet droit vers l'intérieur ; renvoie [(dist, rgb)]"""
    out = []
    for k in range(n):
        d = 6 + k * pas
        x = cx0 + xd - d if vers_gauche else cx0 + xd + d
        out.append((d, med(im, x - 3, cy0 + dy, x + 4, cy0 + dy + dyh)))
    return out


def main():
    ims = {}
    for nom, (p, cx0, cy0, cx1, cy1) in (("REF", REF), ("CAP", CAP)):
        im = Image.open(p).convert("RGB")
        print(f"  ouvre {p.split('/')[-1]:34s} {im.size[0]}x{im.size[1]}  cerne ({cx0},{cy0})")
        ims[nom] = (im, cx0, cy0)

    for lib, DY, dec, haut in (("pann  (voile NOIR 18 CSS = 65 px)", PANN, 30, 26),
                               ("elast (voile NOIR 22 CSS = 79 px)", ELAST, 30, 40),
                               ("fen#3 (voile CYAN 10 CSS = 36 px)", FEN, 14, 26)):
        print(f"\n===== {lib} — profil depuis le FILET DROIT vers l'intérieur =====")
        for nom in ("REF", "CAP"):
            im, cx0, cy0 = ims[nom]
            pr = profil_h(im, cx0, cy0, DY[nom] + dec, haut, XD[nom], True, 9, 10)
            s = "  ".join(f"{d:3d}px:#%02x%02x%02x" % p[1] for d, p in
                          [(d, (d, c)) for d, c in pr])
            print(f"  {nom}: {s}")
            b = [c[2] for _, c in pr]
            print(f"       canal B du filet vers le centre : {b}  amplitude {max(b)-min(b)}")


if __name__ == "__main__":
    main()
