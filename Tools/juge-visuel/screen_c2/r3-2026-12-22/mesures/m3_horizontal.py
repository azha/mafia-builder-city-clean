#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m3 — Géométrie horizontale : marges des boîtes, les 3 fenêtres de compteurs et leurs gouttières.

Repères de m1/m2. Unité : % de la largeur du cerne (REF 1038, CAP2400 1044, CAP1920 1044).
Contrôle positif : la marge gauche de l'enseigne (CSS `margin:13px 13px 0` ⇒ 13-5=8 CSS
depuis le cerne = 28,8 px à ×3,6 = 2,77 % de W) doit sortir des DEUX images.
Contrôle négatif : la gouttière des compteurs (CSS `gap:6px` = 21,6 px) ne doit PAS sortir
égale à la marge — sinon le détecteur ne discrimine pas.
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

IMG = {"REF140": (P_REF140, (21, 452, 1058, 2078)),
       "CAP2400": (P_CAP2400, (18, 522, 1061, 2133)),
       "CAP1920": (P_CAP1920, (18, 421, 1061, 1653))}

# bandes horizontales où sonder, en % de W depuis le haut du cerne (communes aux 3 images)
BANDES = {"enseigne (filet lateral)": (6.0, 16.0),
          "compteurs (filets lateraux)": (23.0, 31.0),
          "elast (filet lateral)": (40.0, 60.0)}

FILET = (42, 54, 72)
ORR = (176, 141, 62)


def proche(px, c, tol):
    return all(abs(px[i] - c[i]) <= tol for i in range(3))


def colonnes(im, bb, y0p, y1p, cible, tol, part=0.5):
    x0, y0, x1, y1 = bb
    W = x1 - x0 + 1
    ya, yb = y0 + int(y0p * W / 100), y0 + int(y1p * W / 100)
    px = im.load()
    n = yb - ya
    out = []
    for x in range(x0, x1 + 1):
        c = sum(1 for y in range(ya, yb) if proche(px[x, y], cible, tol))
        if c >= part * n:
            out.append(x)
    gr = []
    for x in out:
        if gr and x - gr[-1][-1] <= 3:
            gr[-1].append(x)
        else:
            gr.append([x])
    return [(g[0], g[-1]) for g in gr], W


def main():
    for nom, (p, bb) in IMG.items():
        im = Image.open(p).convert("RGB")
        print(f"\n===== {nom} — {p.split('/')[-1]} — {im.size[0]}x{im.size[1]} =====")
        x0, y0, x1, y1 = bb
        W = x1 - x0 + 1
        print(f"  cerne W={W} px")
        for lib, (a, b) in BANDES.items():
            gr, _ = colonnes(im, bb, a, b, FILET, 26)
            s = "  ".join(f"[{g0-x0}..{g1-x0}]={100*(g0-x0)/W:.2f}%" for g0, g1 in gr)
            print(f"  {lib:28s} {len(gr)} filet(s) : {s}")
            if len(gr) == 9:
                # 6 filets latéraux (3 fenêtres) + 3 repères CENTRAUX : le creux entre les
                # deux zéros, détecté parce que son anti-crénelage passe par #2a3648. On les
                # sépare par la LARGEUR du groupe : un filet fait ~3 px, le creux ~7-8 px.
                fil = [g for g in gr if g[1] - g[0] <= 4]
                ctr = [g for g in gr if g[1] - g[0] > 4]
                print(f"       {len(fil)} filets (<=4 px) : " +
                      "  ".join(f"{100*(g[0]-x0)/W:.2f}%" for g in fil))
                print(f"       {len(ctr)} centres (>4 px, creux entre les deux zéros) : " +
                      "  ".join(f"{100*(g[0]-x0)/W:.2f}%" for g in ctr))
                larg = [fil[i + 1][1] - fil[i][0] + 1 for i in range(0, 6, 2)]
                gout = [fil[i + 1][0] - fil[i][1] - 1 for i in range(1, 4, 2)]
                print(f"       largeurs des 3 fenêtres : {larg} px = "
                      f"{[round(100 * l / W, 2) for l in larg]} % de W")
                print(f"       gouttières (CSS gap:6px = 21,6 px) : {gout} px = "
                      f"{[round(100 * g / W, 2) for g in gout]} % de W")
        # cadre du CTA (or) — bande sous le pann
        yr = {"REF140": (145.5, 152.0), "CAP2400": (138.8, 145.5), "CAP1920": (102.5, 109.0)}[nom]
        gr, _ = colonnes(im, bb, yr[0], yr[1], ORR, 40)
        print(f"  {'cta6 (filets lateraux or)':28s} {len(gr)} filet(s) : " +
              "  ".join(f"[{g0-x0}..{g1-x0}]={100*(g0-x0)/W:.2f}%" for g0, g1 in gr))


if __name__ == "__main__":
    main()
