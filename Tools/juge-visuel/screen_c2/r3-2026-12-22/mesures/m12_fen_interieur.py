#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m12 — Le CŒUR de la fenêtre de compteur : rampe ou MARCHE ?

Pourquoi ce script existe : m10 profilait la bande fen+6..+22 px sous le filet haut. Le
« plaque » qu'on voit à l'œil commence ~25-30 px à l'intérieur de CHAQUE bord : m10 passait
au-dessus, et son pic à dx 136-160 est la bavure du `text-shadow` des chiffres, PAS le voile.
Le cœur de la fenêtre du JEU n'avait jamais été échantillonné.

CSS : `.fen{background:#0a0e16;box-shadow:inset 0 0 10px #7fd4d91f}`. Un `inset` CSS est une
RAMPE douce ; une plaque posée en image 9-slice a une MARCHE. On ne juge donc pas l'amplitude
(elle peut être égale) mais la FORME : le plus gros saut sur 2 px.

Profil 1 (vertical)   : colonne à dx +52 du filet gauche de la fenêtre #1 — à l'écart des
                        chiffres (encre à dx 128..196) et du disque de halo.
Profil 2 (horizontal) : rangée à mi-hauteur de la fenêtre, du filet gauche jusqu'à dx 110,
                        donc avant les chiffres.
Contrôle positif : les deux profils partent du filet `#2a3648` dans les deux images.
Contrôle négatif : le même profil vertical dans `.elast` (aucun voile cyan) doit être PLAT.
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

# (chemin, cerne x0,y0 ; fenêtre #1 : dy haut, dy bas, dx filet gauche, dx filet droit)
REF = (P_REF140, 21, 452, 227, 338, 29, 340)
CAP = (P_CAP2400, 18, 522, 228, 340, 28, 342)


def med(im, x0, y0, x1, y1):
    px = im.load()
    c = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            for i in range(3):
                c[i].append(p[i])
    return tuple(sorted(v)[len(v) // 2] for v in c)


def marche(serie):
    d = [abs(serie[i + 1] - serie[i]) for i in range(len(serie) - 1)]
    return max(d), d.index(max(d))


def main():
    cœurs = {}
    for nom, (p, cx0, cy0, fy0, fy1, fx0, fx1) in (("REF", REF), ("CAP", CAP)):
        im = Image.open(p).convert("RGB")
        print(f"\n===== {nom} — {os.path.basename(p)} — {im.size[0]}x{im.size[1]} =====")
        print(f"  fenêtre #1 : dy {fy0}..{fy1}, dx {fx0}..{fx1} "
              f"({fy1-fy0+1} px de haut, {fx1-fx0+1} px de large)")

        # ---- profil VERTICAL, colonne à dx+52, pas de 2 px, filet à filet
        x = cx0 + fx0 + 52
        pv = [(d, med(im, x - 3, cy0 + fy0 + d, x + 4, cy0 + fy0 + d + 2))
              for d in range(0, fy1 - fy0 - 1, 2)]
        bv = [c[2] for _, c in pv]
        print(f"  PROFIL VERTICAL (dx +52, pas de 2 px) canal B, filet haut -> filet bas :")
        for i in range(0, len(pv), 14):
            print("     " + "  ".join(f"{d:3d}:{c[2]:3d}" for d, c in pv[i:i + 14]))
        m, k = marche(bv)
        print(f"     min {min(bv)}  max {max(bv)}  amplitude {max(bv)-min(bv)}  "
              f"PLUS GROS SAUT SUR 2 px : {m}/255 à dy +{2*k}")
        # cœur = médiane du quart central de la colonne
        a, b = (fy1 - fy0) * 3 // 8, (fy1 - fy0) * 5 // 8
        cœur = med(im, x - 6, cy0 + fy0 + a, x + 7, cy0 + fy0 + b)
        cœurs[nom] = cœur
        print(f"     CŒUR de la fenêtre (quart central de la colonne) : "
              f"#%02x%02x%02x %s" % (cœur[0], cœur[1], cœur[2], cœur))

        # ---- profil HORIZONTAL, mi-hauteur, filet gauche -> dx 110
        ym = cy0 + (fy0 + fy1) // 2
        ph = [(d, med(im, cx0 + fx0 + d, ym - 6, cx0 + fx0 + d + 2, ym + 7))
              for d in range(0, 111, 2)]
        bh = [c[2] for _, c in ph]
        print(f"  PROFIL HORIZONTAL (mi-hauteur, pas de 2 px) canal B, filet -> dx 110 :")
        for i in range(0, len(ph), 14):
            print("     " + "  ".join(f"{d:3d}:{c[2]:3d}" for d, c in ph[i:i + 14]))
        m, k = marche(bh)
        print(f"     min {min(bh)}  max {max(bh)}  amplitude {max(bh)-min(bh)}  "
              f"PLUS GROS SAUT SUR 2 px : {m}/255 à dx +{2*k}")

        # ---- CONTRÔLE NÉGATIF : même profil vertical dans .elast (pas de voile cyan)
        ey0 = {"REF": 373, "CAP": 375}[nom]
        pe = [med(im, x - 3, cy0 + ey0 + d, x + 4, cy0 + ey0 + d + 2) for d in range(10, 120, 10)]
        be = [c[2] for c in pe]
        print(f"  CONTRÔLE NÉGATIF .elast (sans voile cyan) canal B : {be}  "
              f"amplitude {max(be)-min(be)}")

    d = tuple(cœurs["CAP"][i] - cœurs["REF"][i] for i in range(3))
    print(f"\n===== CŒUR de la fenêtre, RÉF vs JEU =====")
    print("  réf #%02x%02x%02x   jeu #%02x%02x%02x   Δ %s  -> %s"
          % (*cœurs["REF"], *cœurs["CAP"], d,
             "ÉGAL (<=6/255)" if max(abs(v) for v in d) <= 6
             else "ÉCART %d/255" % max(abs(v) for v in d)))


if __name__ == "__main__":
    main()
