#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""06 — la deuxième résolution (1080×1920), état par état.

La référence n'a qu'un format : on ne compare donc pas 1920 à la maquette mais 1920 à 2400,
pour savoir si les proportions (en % de la largeur, seule unité stable) se conservent, et si
quelque chose est coupé. Le test de coupe ne soustrait AUCUNE constante tapée : la dernière
encre de `.elast` et la dernière encre du pied sont relevées par balayage.
"""
import os

from _outils import (CAP, bandes_encre, cerne, controle, fin, lignes_h, ouvrir)

ETATS = ("Pistes", "Acteurs", "Vide")
geo, front = {}, {}

print("=== repères et frontières, les 6 captures ===")
for e in ETATS:
    for r in (2400, 1920):
        im, px = ouvrir(os.path.join(CAP, f"E12_Dossier_{e}_1080x{r}.png"))
        x0, y0, x1, y1 = cerne(im, px)
        u = x1 - x0 + 1
        geo[(e, r)] = (px, x0, y0, x1, y1, u)
        front[(e, r)] = [a for a, _ in lignes_h(px, x0, x1, y0 + 4, y1 - 2)]
        print(f"  {e:8s} {r} : cerne L={u} H={y1 - y0 + 1}  frontières "
              + " ".join(str(v) for v in front[(e, r)]))

print()
print("=== gouttières (9 CSS dans la maquette = 33 px-réf), état par état ===")
print("    chaque gouttière est lue ENTRE deux frontières consécutives relevées ci-dessus")
GOUT = {"Pistes": [(2, 3, "bas .fen → haut .elast"), (7, 8, "bas .elast → haut .pann"),
                   (9, 10, "bas .pann → haut CTA")],
        "Acteurs": [(2, 3, "bas .fen → haut .elast"), (10, 11, "bas .elast → haut .pann")],
        "Vide": [(2, 3, "bas .fen → haut .elast"), (4, 5, "bas .elast → haut .pann")]}
for e in ETATS:
    for i, j, lab in GOUT[e]:
        a = front[(e, 2400)][j] - front[(e, 2400)][i]
        b = front[(e, 1920)][j] - front[(e, 1920)][i]
        print(f"  {e:8s} {lab:26s} 2400 : {a:3d} px   1920 : {b:3d} px   rapport {b / a:.2f}")

print()
print("=== ce qui suit la LARGEUR : les blocs internes (état Pistes) ===")
f24, f19 = front[("Pistes", 2400)], front[("Pistes", 1920)]
for lab, i, j in (("haut .pi → 1er cran", 4, 5), ("1er cran → bas .pi", 5, 6),
                  ("haut .pann → bas .pann", 8, 9), ("haut CTA → bas CTA", 10, 11)):
    a, b = f24[j] - f24[i], f19[j] - f19[i]
    print(f"  {lab:26s} 2400 : {a:3d} px   1920 : {b:3d} px   rapport {b / a:.2f}")

print()
print("=== rien de coupé : dernière encre de `.elast`, puis dernière encre du PIED ===")
ZONES = {("Pistes", 2400): ((947, 1583), (1930, 2198)), ("Pistes", 1920): ((764, 1242), (1530, 1718)),
         ("Acteurs", 2400): ((903, 1669), (1980, 2198)), ("Acteurs", 1920): ((719, 1300), (1560, 1718)),
         ("Vide", 2400): ((903, 1787), (1830, 2198)), ("Vide", 1920): ((801, 1307), (1350, 1718))}
for (e, r), ((ea, eb), (pa, pb)) in ZONES.items():
    px, x0, y0, x1, y1, u = geo[(e, r)]
    # on s'arrête 18 px avant le liseré bas : l'ombre interne de `.elast`
    # (`inset 0 0 22px #00000099`) y serait comptée comme de l'encre
    _, b1 = bandes_encre(px, x0 + 62, x1 - 62, ea + 18, eb - 18)  # x0+62 : DANS la boîte, au-delà de son liseré
    _, b2 = bandes_encre(px, x0 + 62, x1 - 62, pa, min(pb, y1) - 2)
    m1 = (eb - 18) - b1[-1][1] if b1 else None
    m2 = y1 - b2[-1][1] if b2 else None
    print(f"  {e:8s} {r} : dernière encre de `.elast` y={b1[-1][1] if b1 else '—'}"
          f" (fin de la zone utile y={eb - 18}) → marge {m1} px"
          f"  |  dernière encre du pied y={b2[-1][1] if b2 else '—'}"
          f" (bas du liseré y={y1}) → marge {m2} px")
    controle(f"{e} {r} — rien de coupé dans `.elast` ni sous le pied",
             (m1 is None or m1 > 0) and (m2 is None or m2 > 0), f"marges {m1} / {m2} px")

print()
print("=== le TYPE suit-il la hauteur ? bandes d'encre de l'enseigne, aux deux résolutions ===")
print("    fenêtre = la boîte `.enseigne` entière, bandes imprimées dans l'ordre")
ENS = {("Pistes", 2400): (560, 745), ("Pistes", 1920): (455, 622),
       ("Vide", 2400): (560, 750), ("Vide", 1920): (455, 648)}
ens = {}
for (e, r), (ya, yb) in ENS.items():
    px, x0, y0, x1, y1, u = geo[(e, r)]
    _, b = bandes_encre(px, x0 + 40, x1 - 40, ya, yb)
    ens[(e, r)] = [c - a + 1 for a, c in b]
    print(f"  {e:8s} {r} : " + " · ".join(f"y{a}..{c} (h={c - a + 1})" for a, c in b))
for e in ("Pistes", "Vide"):
    a, b = ens[(e, 2400)], ens[(e, 1920)]
    for i in range(min(len(a), len(b))):
        if a[i] >= 8:
            print(f"  {e:8s} bande {i + 1} : 2400 {a[i]:3d} px → 1920 {b[i]:3d} px"
                  f"   rapport {b[i] / a[i]:.2f}")

print()
print("=== contrôles ===")
controle("POSITIF — la largeur du panneau est identique aux deux résolutions",
         {g[5] for g in geo.values()} == {1044}, f"{ {g[5] for g in geo.values()} } px")
controle("NÉGATIF — la hauteur du panneau, elle, diffère",
         len({g[4] - g[2] + 1 for g in geo.values()}) == 2,
         f"{sorted({g[4] - g[2] + 1 for g in geo.values()})} px")
fin()
