#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""01 — Correspondance des repères : échelle X, bords latéraux des cartes, frontières verticales.

Contrôle POSITIF  : largeur d'image 1080 des deux côtés ⇒ rapport X attendu 1,000.
Contrôle NÉGATIF  : hauteur d'image 2102 (réf) vs 2400 (capture) ⇒ l'instrument DOIT voir
                    que Y n'est pas comparable en px absolus (on compare des HAUTEURS d'objets,
                    pas des ordonnées).
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 01 — repères ===")
ref = ouvrir(REF)
c24 = ouvrir(CAP24)
c19 = ouvrir(CAP19)
c19b = ouvrir(CAP19B)

print("\n-- contrôle positif : largeurs --")
print(f"  ref.W={ref.size[0]}  cap2400.W={c24.size[0]}  cap1920.W={c19.size[0]}  "
      f"rapport X = {c24.size[0]/ref.size[0]:.3f}")
print("-- contrôle négatif : hauteurs --")
print(f"  ref.H={ref.size[1]}  cap2400.H={c24.size[1]}  rapport Y = {c24.size[1]/ref.size[1]:.3f}"
      "  ⇒ ordonnées NON comparables en px bruts")

# --- bords latéraux : on cherche, sur une ligne qui traverse une carte de famille,
#     le premier et le dernier x dont la couleur sort du fond de page.
def bords(im, y, fond_tol=10):
    px = im.load()
    W = im.size[0]
    fg = px[2, y]  # fond à gauche extrême
    xa = xb = None
    for x in range(W):
        c = px[x, y]
        if max(abs(c[i] - fg[i]) for i in range(3)) > fond_tol:
            xa = x; break
    for x in range(W - 1, -1, -1):
        c = px[x, y]
        if max(abs(c[i] - fg[i]) for i in range(3)) > fond_tol:
            xb = x; break
    return xa, xb

print("\n-- bords latéraux du contenu (ligne traversant la 2e carte, Tarcum) --")
for nom, im, y in (("ref cadre 59", ref, 1190), ("cap 2400", c24, 1235), ("cap 1920", c19, 1133)):
    xa, xb = bords(im, y)
    print(f"  {nom:14s} y={y:5d}  gauche={xa}  droite={xb}  largeur={xb-xa+1}")

print("\n-- frontières verticales (bande centrale x 500-580) --")
for nom, im in (("ref cadre 59", ref), ("cap 2400", c24), ("cap 1920", c19), ("cap 1920 bas", c19b)):
    pr = profil_lignes(im, 500, 580)
    fr = frontieres(pr, 6.0)
    print(f"  {nom}: {len(fr)} sauts ≥6 — {[f[0] for f in fr][:40]}")
