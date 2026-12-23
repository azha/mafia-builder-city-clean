#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""02 — Les quatre cartes de famille : bbox d'encre, hauteurs, gouttières, bord, remplissage.

Méthode : le bord gauche de carte est un liseré plus clair que le fond de page ; on le détecte
par colonne x∈[46,58] puis on groupe en runs verticaux = les cartes.

Contrôle POSITIF : le fond de page hors carte (médiane 24×24) — attendu ÉGAL réf/jeu.
Contrôle NÉGATIF : le nombre de runs doit être 4 côté réf (4 familles) ; si l'instrument en
                   trouve 1 ou 12, il ne mesure pas des cartes.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 02 — cartes de famille ===")

def runs_cartes(im, y0, y1, xa=46, xb=58, delta=18):
    px = im.load()
    fond, _ = mediane(im, 10, (y0 + y1) // 2 - 12, 34, (y0 + y1) // 2 + 12)
    seuil = sum(fond) / 3 + delta
    marque = []
    for y in range(y0, y1):
        v = max(sum(px[x, y]) / 3 for x in range(xa, xb))
        marque.append(v > seuil)
    runs = []
    d = None
    for i, m in enumerate(marque):
        if m and d is None:
            d = y0 + i
        elif not m and d is not None:
            if y0 + i - d >= 40:
                runs.append((d, y0 + i - 1))
            d = None
    if d is not None and y1 - d >= 40:
        runs.append((d, y1 - 1))
    return runs, fond


def bord_droit(im, y, x_depart=1060):
    """Dernier x (en venant de la droite) dont la ligne porte le liseré de carte."""
    px = im.load()
    fond, _ = mediane(im, 10, y - 10, 34, y + 10)
    seuil = sum(fond) / 3 + 18
    for x in range(x_depart, 900, -1):
        if sum(px[x, y]) / 3 > seuil:
            return x
    return None


for nom, chemin, y0, y1 in (("RÉF cadre 59", REF, 900, 1640),
                            ("CAP 1080x2400", CAP24, 950, 1700),
                            ("CAP 1920 bas", CAP19B, 620, 1380)):
    im = ouvrir(chemin)
    runs, fond = runs_cartes(im, y0, y1)
    print(f"\n-- {nom} --  fond de page (médiane 24x24) = {fond}")
    print(f"   runs détectés : {len(runs)}  (contrôle négatif : attendu 4)")
    prev = None
    for i, (a, b) in enumerate(runs):
        h = b - a + 1
        xd = bord_droit(im, (a + b) // 2)
        g = f"gouttière avec la précédente = {a - prev - 1:3d} px" if prev else ""
        rempl, n = mediane(im, 700, a + 20, 760, a + 44)
        print(f"   carte {i+1}: y {a}..{b}  hauteur={h:3d} px  bord droit x={xd}  "
              f"remplissage(700-760)={rempl}  {g}")
        prev = b
    if len(runs) >= 2:
        gs = [runs[i][0] - runs[i-1][1] - 1 for i in range(1, len(runs))]
        print(f"   gouttières : {gs}")
