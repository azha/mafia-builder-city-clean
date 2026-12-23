#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m9 — Balayage exhaustif : superposition réf/jeu, calée sur le cerne, pour trouver ce que
les fiches n'auraient PAS listé (le mandat §2 : « tout ce qui est visible reçoit une fiche »).

Deux calages, parce que le panneau est élastique :
  - HAUT  : cerne haut aligné, de l'enseigne au haut de l'élastique ;
  - BAS   : cerne bas aligné, du haut du .pann au bas du cerne.
En X : la largeur du cerne est redimensionnée (1044 -> 1038), facteur 0,9943.
On imprime, bande de 20 px par bande de 20 px, le nombre de pixels dont un canal s'écarte de
plus de 24/255 — une bande muette dit « rien de non listé ici », une bande bruyante dit où
regarder.

⚠️ PORTÉE RÉELLE, corrigée le 23/12 : ce balayage ne tranche QUE les bandes SANS encre.
Toute bande de texte sort à 10-44 % des deux côtés, parce qu'un décalage sous-pixel et le
ré-échantillonnage 1044 -> 1038 px suffisent à faire basculer les franges d'anti-crénelage —
et parce qu'en bas les deux images ne sont PAS superposables (le jeu porte une .note6 de plus
et un .pann plus court d'une ligne : jusqu'à ~43 px de décalage de registre). La 1re version
annonçait comme contrôle positif que les bandes du titre et des compteurs seraient muettes :
sa propre sortie les donne à 13-24 %. Ce contrôle est RETIRÉ.

Contrôle positif (le seul qui tienne) : les bandes SANS encre — dy 10, 30, 110, 170, 190, 350
et tout l'intérieur de l'élastique — doivent sortir sous 1 %.
Contrôle négatif : la bande du CTA (« INJECTER » vs « BLANCHIR », ASSUMÉ) doit sortir
BRUYANTE — sinon le balayage ne voit rien.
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
SEUIL = 24


def charger():
    out = []
    for p, x0, y0, x1, y1 in (REF, CAP):
        im = Image.open(p).convert("RGB")
        print(f"  ouvre {p.split('/')[-1]:34s} {im.size[0]}x{im.size[1]}")
        out.append((im, x0, y0, x1, y1))
    return out


def bande(a, b, dyA, dyB, h, ancA, ancB):
    """découpe la bande [dy, dy+h] de chaque image, met la capture à la largeur de la réf."""
    (ia, ax0, ay0, ax1, ay1) = a
    (ib, bx0, by0, bx1, by1) = b
    ya = (ay0 if ancA == "h" else ay1) + dyA
    yb = (by0 if ancB == "h" else by1) + dyB
    ca = ia.crop((ax0, ya, ax1 + 1, ya + h))
    cb = ib.crop((bx0, yb, bx1 + 1, yb + h)).resize(ca.size, Image.LANCZOS)
    pa, pb = ca.load(), cb.load()
    n = 0
    pires = []
    for y in range(ca.size[1]):
        for x in range(ca.size[0]):
            d = max(abs(pa[x, y][i] - pb[x, y][i]) for i in range(3))
            if d > SEUIL:
                n += 1
                pires.append((d, x, y))
    pires.sort(reverse=True)
    return n, ca.size[0] * ca.size[1], pires[:3]


def main():
    a, b = charger()
    print(f"\n===== CALAGE HAUT (cerne haut aligné) — dy 10 -> 370 =====")
    print("   dy    pixels >24/255   part      pire écart (d, x, y_local)")
    for dy in range(10, 371, 20):
        n, tot, p = bande(a, b, dy, dy, 20, "h", "h")
        print(f"  {dy:4d}   {n:8d}/{tot:<7d} {100*n/tot:6.2f} %   {p[:1]}")
    print(f"\n===== CALAGE BAS (cerne bas aligné) — dy -450 -> -10 =====")
    print("   dy    pixels >24/255   part      pire écart (d, x, y_local)")
    for dy in range(-450, -9, 20):
        n, tot, p = bande(a, b, dy, dy, 20, "b", "b")
        print(f"  {dy:5d}  {n:8d}/{tot:<7d} {100*n/tot:6.2f} %   {p[:1]}")
    print("\n===== ÉLASTIQUE : calage sur le HAUT de la boîte .elast "
          "(réf dy 373, jeu dy 375) =====")
    print("   dy_elast  pixels >24/255   part")
    for d in range(10, 740, 40):
        n, tot, p = bande(a, b, 373 + d, 375 + d, 20, "h", "h")
        print(f"  {d:8d}  {n:8d}/{tot:<7d} {100*n/tot:6.2f} %   {p[:1]}")


if __name__ == "__main__":
    main()
