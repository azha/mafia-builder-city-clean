#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""01 — repères (échelle, offset) et rythme vertical / largeurs, pour les trois états.

Unité unique : `u` = largeur EXTÉRIEURE du liseré d'or `.cerne`. Toute ordonnée est donnée en ‰
de `u` depuis le haut du liseré, puis reconvertie en px à l'échelle de la référence (× 1038).
Aucune comparaison en y absolu : `.elast` est `flex:1` et absorbe la différence de format
(9:17,5 pour la maquette, 9:20 et 9:16 pour les captures).
"""
from _outils import (CAP, REF, RND, cerne, colonnes_v, controle, fin, lignes_h, ouvrir,
                     rendus_presents)
import os

rendus_presents()
U_REF = 1038

CAS = [("REF 131 pistes", os.path.join(REF, "reference-1080x2102.png")),
       ("CAP Pistes 2400", os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png")),
       ("CAP Pistes 1920", os.path.join(CAP, "E12_Dossier_Pistes_1080x1920.png")),
       ("REF 133 acteurs", os.path.join(RND, "cadre-133.png")),
       ("CAP Acteurs 2400", os.path.join(CAP, "E12_Dossier_Acteurs_1080x2400.png")),
       ("CAP Acteurs 1920", os.path.join(CAP, "E12_Dossier_Acteurs_1080x1920.png")),
       ("REF 135 vide", os.path.join(RND, "cadre-135.png")),
       ("CAP Vide 2400", os.path.join(CAP, "E12_Dossier_Vide_1080x2400.png")),
       ("CAP Vide 1920", os.path.join(CAP, "E12_Dossier_Vide_1080x1920.png"))]

geo, front = {}, {}
print("=== repères ===")
for nom, chemin in CAS:
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    u = x1 - x0 + 1
    geo[nom] = (px, x0, y0, x1, y1, u)
    print(f"  {nom:17s} cerne x[{x0}..{x1}] u={u}  y[{y0}..{y1}] H={y1 - y0 + 1}")

print()
print("=== frontières de boîtes (#2a3648), en ‰ de u et en px-réf ===")
for nom, _ in CAS:
    px, x0, y0, x1, y1, u = geo[nom]
    b = lignes_h(px, x0, x1, y0 + 4, y1 - 2)
    front[nom] = [(a, (a - y0) / u * 1000) for a, _ in b]
    print(f"  {nom:17s} " + " · ".join(f"{p:.1f}‰" for _, p in front[nom]))
    print(f"  {'':17s} " + " · ".join(f"y{a}" for a, _ in front[nom]))

print()
print("=== appariement référence / capture 2400, frontière par frontière ===")
PAIRES = [("PISTES", "REF 131 pistes", "CAP Pistes 2400",
           ["haut enseigne", "haut .fen", "bas .fen", "haut .elast", "haut .pi",
            "1er cran", "bas .pi", "bas .elast", "haut .pann", "bas .pann"]),
          ("ACTEURS", "REF 133 acteurs", "CAP Acteurs 2400",
           ["haut enseigne", "haut .fen", "bas .fen", "haut .elast", "haut ligne1",
            "bas ligne1", "haut ligne2", "bas ligne2", "haut ligne3", "bas ligne3"]),
          ("VIDE", "REF 135 vide", "CAP Vide 2400",
           ["haut enseigne", "haut .fen", "bas .fen", "haut .elast"])]
for titre, a, b, noms in PAIRES:
    print(f"  --- {titre} ---")
    for i, lab in enumerate(noms):
        pa, pb = front[a][i][1], front[b][i][1]
        d = (pb - pa) / 1000 * U_REF
        print(f"    {lab:16s} réf {pa:8.1f}‰   jeu {pb:8.1f}‰   Δ {pb - pa:+6.1f}‰ = {d:+6.1f} px-réf")

print()
print("=== largeurs : bords verticaux des 3 colonnes `.pi` et des 2 premières `.fen` ===")
for nom, yfen, ypi in (("REF 131 pistes", (710, 800), (890, 1220)),
                       ("CAP Pistes 2400", (790, 900), (990, 1280)),
                       ("CAP Pistes 1920", (660, 740), (810, 1100))):
    px, x0, y0, x1, y1, u = geo[nom]
    for lab, (ya, yb) in (("fen", yfen), ("pi", ypi)):
        c = colonnes_v(px, x0 + 2, x1 - 2, ya, yb)
        print(f"  {nom:17s} {lab}: " + " · ".join(f"{(k[0] - x0) / u * 1000:.1f}‰" for k in c))

print()
print("=== contrôles ===")
controle("POSITIF — la marge haute de l'enseigne (13 CSS) est la même partout",
         max(abs(front[n][0][1] - 22.1) for n, _ in CAS) < 0.5,
         " ".join(f"{front[n][0][1]:.1f}" for n, _ in CAS) + " ‰")
lg = {geo[n][5] for n, _ in CAS if n.startswith("CAP")}
controle("POSITIF — toutes les captures ont la même largeur de panneau", lg == {1044}, f"{lg} px")
dp = front["CAP Pistes 2400"][2][1] - front["CAP Pistes 2400"][1][1]
dv = front["CAP Vide 2400"][2][1] - front["CAP Vide 2400"][1][1]
controle("NÉGATIF — la rangée `.fen` de Pistes est plus haute que celle de Vide "
         "(libellé sur 2 lignes)", dp - dv > 15, f"{dp:.1f}‰ contre {dv:.1f}‰ (Δ {dp - dv:+.1f}‰)")
fin()
