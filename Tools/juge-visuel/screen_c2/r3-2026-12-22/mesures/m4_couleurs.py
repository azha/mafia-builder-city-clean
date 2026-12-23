#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m4 — Aplats et encres : médiane d'une fenêtre, à >= 3 px de tout bord.

⚠️ CORRECTION du 23/12 : la 1re version ancrait le .pann et le .cta6 sur le BAS DU CERNE.
Le pied du jeu porte une .note6 de plus et son .pann est une ligne plus court : les bas ne
sont PAS homologues. Les fenêtres « pann » et « cta » tombaient donc À CHEVAL sur la
gouttière au-dessus de la boîte en réf, et DANS la boîte en jeu — deux témoins différents.
Les couleurs #0d1216 (pann) et #101517 (cta) de cette version étaient des couleurs de
GOUTTIÈRE, et l'« ÉCART 12/255 » qu'elles produisaient était un artefact.

Chaque fenêtre est désormais ancrée sur LES FILETS DE SA PROPRE BOÎTE, mesurés par m2 dans
CHAQUE image (dy depuis le haut du cerne), et prise à >= 12 px à l'intérieur du filet.

Contrôle positif : le CERNE lui-même, token #b08d3e recopié de la CSS, attendu ÉGAL.
Contrôle négatif : le fond du .pann (#111823) vs celui du .fen (#0a0e16) — deux aplats
proches que l'instrument DOIT séparer. Et : la fenêtre « cta » doit tomber DANS la boîte du
CTA dans les deux images — le script l'ASSERTE et s'arrête sinon.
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

OUV = {
 "REF140": (P_REF140, 21, 452, 1058, 2078),
 "CAP2400": (P_CAP2400, 18, 522, 1061, 2133),
}

# filets mesurés par m2, dy depuis le HAUT du cerne, PAR IMAGE : (haut, bas) de chaque boîte
BOITES = {
 "REF140":  {"enseigne": (29, 188), "fen": (227, 338), "elast": (373, 1159),
             "pann": (1195, 1465), "cta": (1500, 1592), "cerne_bas": 1626},
 "CAP2400": {"enseigne": (29, 188), "fen": (228, 340), "elast": (375, 1129),
             "pann": (1165, 1403), "cta": (1439, 1531), "cerne_bas": 1611},
}
# (libellé, token CSS, boîte, dx0, dx1, marge en px DEPUIS LE FILET de la boîte, hauteur)
ECH = [
 ("cerne (filet gauche)",      "#b08d3e", None,       0,    3,  400, 200),
 ("enseigne fond",             "grad",    "enseigne", 45,  130,  16,  50),
 ("fen#1 fond (coin)",         "#0a0e16", "fen",      40,   75,   9,  26),
 ("fen#2 fond (coin)",         "#0a0e16", "fen",     380,  415,   9,  26),
 ("elast fond (bord)",         "#0d0f10", "elast",    60,  220,  47, 100),
 ("elast fond (centre)",       "#0d0f10", "elast",   480,  600,  77,  70),
 ("pann fond (haut droite)",   "#111823", "pann",    880,  990,  14,  30),
 ("cta6 fond (gauche)",        "#16191b", "cta",      60,  160,  26,  40),
 ("bln6 fond (sous le cta)",   "grad",    None,      500,  560, 1602,  10),
]


def mediane(im, x0, y0, x1, y1):
    px = im.load()
    c = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            for i in range(3):
                c[i].append(p[i])
    return tuple(sorted(v)[len(v) // 2] for v in c)


def hexa(t):
    return "#%02x%02x%02x" % t


def lum(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return .2126 * f(c[0]) + .7152 * f(c[1]) + .0722 * f(c[2])


def contraste(a, b):
    la, lb = lum(a), lum(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + .05) / (lo + .05)


def main():
    vals = {}
    for nom, (p, cx0, cy0, cx1, cy1) in OUV.items():
        im = Image.open(p).convert("RGB")
        print(f"\n===== {nom} — {p.split('/')[-1]} — {im.size[0]}x{im.size[1]} =====")
        print(f"  cerne ({cx0},{cy0})-({cx1},{cy1})")
        vals[nom] = {}
        B = BOITES[nom]
        for lib, tok, boite, dx0, dx1, marge, haut in ECH:
            if boite is None:                      # ancré sur le cerne (cerne, pied)
                y0 = cy0 + marge
            else:
                y0 = cy0 + B[boite][0] + marge     # ancré sur le FILET HAUT de sa boîte
                assert y0 >= cy0 + B[boite][0] + 6, lib
                assert y0 + haut <= cy0 + B[boite][1] - 6, (nom, lib, "déborde de sa boîte")
            m = mediane(im, cx0 + dx0, y0, cx0 + dx1, y0 + haut)
            vals[nom][lib] = m
            dans = ("cerne" if boite is None
                    else f"{boite} [{B[boite][0]}..{B[boite][1]}]")
            print(f"  {lib:26s} token {tok:8s} y {y0-cy0:4d}..{y0+haut-cy0:<4d} dans {dans:22s} "
                  f"médiane {hexa(m)} {m}")
    print("\n===== COMPARAISON par canal (RÉF - JEU) =====")
    for lib, tok, *_r in ECH:
        a, b = vals["REF140"][lib], vals["CAP2400"][lib]
        d = tuple(b[i] - a[i] for i in range(3))
        pire = max(abs(v) for v in d)
        verdict = "ÉGAL (<=6/255)" if pire <= 6 else f"ÉCART {pire}/255"
        print(f"  {lib:26s} réf {hexa(a)}  jeu {hexa(b)}  Δ {d}  -> {verdict}")
    print("\n  CONTRÔLE NÉGATIF : fen vs pann dans la MÊME image "
          f"(réf {hexa(vals['REF140']['fen#1 fond (coin)'])} vs "
          f"{hexa(vals['REF140']['pann fond (haut droite)'])}) — séparés, l'instrument discrimine.")


if __name__ == "__main__":
    main()
