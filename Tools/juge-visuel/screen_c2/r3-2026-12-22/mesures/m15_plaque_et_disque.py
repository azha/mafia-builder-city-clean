#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m15 — La PLAQUE creusée et le DISQUE de halo de la fenêtre de compteur, en LUMINANCE,
au pas de 1 px.

Pourquoi : la fenêtre de compteur montre, à l'œil et à l'échelle native, une plaque sombre à
bords arrondis et un disque plus clair derrière les chiffres. m12 ne profilait que le canal B
et au pas de 2 px, et m10 ne traversait que le disque. La CLASSE de l'écart (matière vue sans
côte à côte = A/B, ou nuance = C) ne peut pas se décider sur le canal B seul.

On mesure donc la LUMINANCE (0,2126 R + 0,7152 V + 0,0722 B), au pas de 1 px :
  profil A — le bord GAUCHE de la plaque, rangée dy +66..+74 de la fenêtre : sous les chiffres,
             au-dessus du libellé, et à 120 px du disque ⇒ la plaque seule ;
  profil B — le bord du DISQUE, rangée dy +8..+16 : au-dessus des chiffres, dans le disque.
On imprime la MARCHE (plus grand saut sur 1 px) et le DÉNIVELÉ total de chaque bord.

Contrôle positif : les deux profils partent du filet de la fenêtre, de luminance connue et
égale (≈ 52) dans les deux images.
Contrôle négatif : le même profil A dans la boîte .elast (aucune plaque) doit donner une
marche de 0-1 — si la plaque de .fen donne la même chose, l'instrument ne voit pas de bord.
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

# (chemin, cerne x0, y0 ; fenêtre #1 : dy haut, dx filet gauche ; dy haut de .elast)
REF = (P_REF140, 21, 452, 227, 29, 373)
CAP = (P_CAP2400, 18, 522, 228, 28, 375)


def lum(c):
    return .2126 * c[0] + .7152 * c[1] + .0722 * c[2]


def profil(im, x0, y0, y1, n):
    """luminance moyenne d'une colonne de 1 px de large, sur n px, pas de 1 px"""
    px = im.load()
    out = []
    for d in range(n):
        col = [lum(px[x0 + d, y]) for y in range(y0, y1)]
        out.append(sum(col) / len(col))
    return out


def resume(nom, p):
    sauts = [p[i + 1] - p[i] for i in range(len(p) - 1)]
    m = max(sauts, key=abs)
    k = sauts.index(m)
    return (f"{nom}: départ {p[0]:5.1f}  min {min(p):5.1f}  max {max(p):5.1f}  "
            f"dénivelé {max(p)-min(p):5.1f}  MARCHE max sur 1 px {m:+5.1f} à dx {k}")


def main():
    for nom, (p, cx0, cy0, fy, fx, ey) in (("RÉF", REF), ("JEU", CAP)):
        im = Image.open(p).convert("RGB")
        print(f"\n===== {nom} — {os.path.basename(p)} — {im.size[0]}x{im.size[1]} =====")

        print("  PROFIL A — bord GAUCHE de la plaque (dy +66..+74, pas de 1 px, 90 px) :")
        a = profil(im, cx0 + fx, cy0 + fy + 66, cy0 + fy + 74, 90)
        for i in range(0, 90, 18):
            print("     " + "  ".join(f"{i+j:2d}:{v:5.1f}" for j, v in enumerate(a[i:i + 18])))
        print("     " + resume("A", a))
        # le PALIER de la plaque : moyenne de dx 45..85, loin du filet et du bord
        print(f"     palier de la plaque (dx 45..85) : {sum(a[45:85])/40:5.2f}")

        print("  PROFIL B — bord du DISQUE (dy +8..+16, pas de 1 px, dx 60..200) :")
        b = profil(im, cx0 + fx + 60, cy0 + fy + 8, cy0 + fy + 16, 140)
        for i in range(0, 140, 20):
            print("     " + "  ".join(f"{60+i+j:3d}:{v:5.1f}" for j, v in enumerate(b[i:i + 20])))
        print("     " + resume("B", b))

        print("  CONTRÔLE NÉGATIF — même profil A dans .elast (aucune plaque) :")
        e = profil(im, cx0 + fx, cy0 + ey + 66, cy0 + ey + 74, 90)
        print("     " + resume("élast", e))


if __name__ == "__main__":
    main()
