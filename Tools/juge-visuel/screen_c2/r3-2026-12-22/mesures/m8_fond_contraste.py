#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m8 — Le FOND du panneau (3 dégradés superposés) et les CONTRASTES texte/fond.

CSS `.bln6` : radial or (72% 40% at 50% 22%, rgba(217,171,78,.15)) + radial cyan
(90% 60% at 50% 96%, rgba(127,212,217,.07)) + linéaire 178deg #111823 → #0b1016 → #0d0f10.
Un dégradé ne se lit pas sur un pixel : on profile une COLONNE vide d'encre (la gouttière
entre le cerne et le filet gauche des boîtes, large de ~27 px) du haut au bas du panneau.

Contrastes : mesurés sur l'ART RÉEL (encre médiane mesurée en m7 contre le fond médian
mesuré ici), pas sur un gris choisi.

Contrôle positif : le fond au MÊME % de hauteur de panneau, réf vs jeu.
Contrôle négatif : le haut du panneau (radial or, chaud) doit sortir PLUS CHAUD que le
milieu dans la référence — si le profil ne voit pas ça, il ne voit pas de dégradé.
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

# filets mesurés par m2, dy depuis le HAUT du cerne, PAR IMAGE (haut, bas de chaque boîte)
BOITES = {
 "REF": {"enseigne": (29, 188), "fen": (227, 338), "elast": (373, 1159),
         "pann": (1195, 1465), "cta": (1500, 1592)},
 "CAP": {"enseigne": (29, 188), "fen": (228, 340), "elast": (375, 1129),
         "pann": (1165, 1403), "cta": (1439, 1531)},
}


def med(im, x0, y0, x1, y1):
    px = im.load()
    c = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            for i in range(3):
                c[i].append(p[i])
    return tuple(sorted(v)[len(v) // 2] for v in c)


def lumrel(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return .2126 * f(c[0]) + .7152 * f(c[1]) + .0722 * f(c[2])


def contraste(a, b):
    la, lb = lumrel(a), lumrel(b)
    return (max(la, lb) + .05) / (min(la, lb) + .05)


def main():
    prof = {}
    for nom, (p, cx0, cy0, cx1, cy1) in (("REF", REF), ("CAP", CAP)):
        im = Image.open(p).convert("RGB")
        print(f"  ouvre {p.split('/')[-1]:34s} {im.size[0]}x{im.size[1]}")
        H = cy1 - cy0
        prof[nom] = []
        # gouttière gauche du panneau : entre le cerne (x0+3) et le filet des boîtes (x0+29)
        for q in range(0, 101, 10):
            y = cy0 + round(q * H / 100)
            y = min(max(y, cy0 + 6), cy1 - 8)
            prof[nom].append((q, med(im, cx0 + 9, y - 5, cx0 + 25, y + 6)))
    print("\n===== Profil du FOND, gouttière gauche, en % de la hauteur du panneau =====")
    print("   %H   RÉF        JEU        Δ par canal")
    for i, (q, c) in enumerate(prof["REF"]):
        d = prof["CAP"][i][1]
        dd = tuple(d[j] - c[j] for j in range(3))
        pire = max(abs(v) for v in dd)
        hc = "#%02x%02x%02x" % c
        hd = "#%02x%02x%02x" % d
        print(f"  {q:3d}%  {hc}  {hd}  {str(dd):16s} "
              f"{'ÉGAL' if pire <= 6 else 'ÉCART ' + str(pire)}")
    print("\n  CONTRÔLE NÉGATIF (chaleur du haut) — indice R-B du fond :")
    for nom in ("REF", "CAP"):
        v = [(q, c[0] - c[2]) for q, c in prof[nom]]
        print(f"    {nom}: " + "  ".join(f"{q}%:{d:+d}" for q, d in v))

    # ---- contrastes, encres mesurées en m7 contre le fond de la boîte mesuré ici
    print("\n===== CONTRASTES (encre médiane m7 / fond médian de sa boîte) =====")
    FOND = {}
    for nom, (p, cx0, cy0, cx1, cy1) in (("REF", REF), ("CAP", CAP)):
        im = Image.open(p).convert("RGB")
        B = BOITES[nom]
        # ⚠️ CORRECTION du 23/12 (même défaut qu'en m4) : les fonds du .pann et du .cta6
        # étaient ancrés sur le BAS DU CERNE. Le pied du jeu porte une .note6 de plus et son
        # .pann est une ligne plus court : les bas ne sont pas homologues, et les fenêtres
        # tombaient à cheval sur la gouttière en réf. Chaque fond est désormais pris dans SA
        # PROPRE boîte, filets mesurés par m2 dans CHAQUE image.
        FOND[nom] = {
            "enseigne": med(im, cx0 + 45, cy0 + B["enseigne"][0] + 16,
                            cx0 + 130, cy0 + B["enseigne"][0] + 66),
            "fen": med(im, cx0 + 40, cy0 + B["fen"][0] + 9,
                       cx0 + 75, cy0 + B["fen"][0] + 35),
            "elast": med(im, cx0 + 480, cy0 + B["elast"][0] + 77,
                         cx0 + 600, cy0 + B["elast"][0] + 147),
            "pann": med(im, cx0 + 880, cy0 + B["pann"][0] + 14,
                        cx0 + 990, cy0 + B["pann"][0] + 44),
            "cta": med(im, cx0 + 60, cy0 + B["cta"][0] + 26,
                       cx0 + 160, cy0 + B["cta"][0] + 66),
            "pied": med(im, cx0 + 480, cy1 - 24, cx0 + 560, cy1 - 14),
        }
        for b in ("enseigne", "fen", "elast", "pann", "cta"):
            assert B[b][0] < B[b][1], b   # la fenêtre est dans la boîte, par construction
    ENCRES = [  # (libellé, boîte, encre REF, encre JEU, taille : 'grand' >= 24 px CSS*3.6)
        ("titre « La filière »", "enseigne", (0xf2, 0xc9, 0x6b), (0xf2, 0xc9, 0x6a), "grand"),
        ("sous-titre", "enseigne", (0xb9, 0xad, 0x92), (0xb9, 0xad, 0x92), "petit"),
        ("compteur « 00 »", "fen", (0x7f, 0xd4, 0xd9), (0x7f, 0xd4, 0xd9), "grand"),
        ("libellé compteur", "fen", (0x8a, 0x97, 0x9c), (0x8a, 0x97, 0x9c), "petit"),
        ("italique « rien »", "elast", (0x7a, 0x83, 0x8d), (0x7a, 0x83, 0x8d), "petit"),
        ("pann b", "pann", (0xea, 0xe0, 0xc8), (0xea, 0xe0, 0xc8), "grand"),
        ("pann small", "pann", (0xb9, 0xad, 0x92), (0xb9, 0xad, 0x92), "petit"),
        ("cta6", "cta", (0xf2, 0xc9, 0x6b), (0xf2, 0xc9, 0x6a), "petit"),
    ]
    for lib, boite, er, ej, taille in ENCRES:
        cr = contraste(er, FOND["REF"][boite])
        cj = contraste(ej, FOND["CAP"][boite])
        seuil = 3.0 if taille == "grand" else 4.5
        hr = "#%02x%02x%02x" % FOND["REF"][boite]
        hj = "#%02x%02x%02x" % FOND["CAP"][boite]
        etat = 'OK' if cj >= seuil else 'SOUS LE SEUIL EN JEU'
        aussi = '' if cr >= seuil else '  (réf aussi sous le seuil)'
        print(f"  {lib:22s} fond réf {hr} / jeu {hj}  "
              f"réf {cr:5.2f}:1  jeu {cj:5.2f}:1  seuil {seuil}:1  {etat}{aussi}")
    hp = "#%02x%02x%02x" % FOND["CAP"]["pied"]
    cn = contraste((0x8a, 0x97, 0x9c), FOND["CAP"]["pied"])
    print(f"\n  note6 (jeu seul, ASSUMÉ Q2) : encre #8a979c sur le pied {hp} "
          f"= {cn:.2f}:1 (seuil 4,5:1)")


if __name__ == "__main__":
    main()
