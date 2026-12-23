#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Juge visuel ⊥ — ecran (16) La Revue du jour — r2 2026-12-22
05 — fiches des parties NOMINALES de l'autorite (cartes, medaillons d'avatar,
cadrans, paire creme du pied). Aucune capture de la passe ne les montre : ces
fiches ne servent pas a un ecart, elles servent au tour suivant, pour que le
prochain juge n'ait pas a re-mesurer la maquette.

CONTROLE POSITIF : les trois medaillons d'avatar doivent sortir a la MEME
                   largeur (144 px) et a la meme abscisse — un instrument qui
                   les donne differents mesure autre chose.
"""
from PIL import Image

from pathlib import Path

RACINE = Path(__file__).resolve().parents[5]
D = str(RACINE / "Tools" / "juge-visuel" / "revue-du-jour") + "/"


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


R = Image.open(D + "reference-1080x2102.png").convert("RGB")
print("=== 05-fiches-autorite ===")
print("   ouvert reference-1080x2102.png", R.size)
px = R.load()
H = R.size[1]

navy = lambda p: p[2] > p[0] + 8 and lum(p) < 75
orr = lambda p: p[0] > 120 and p[0] - p[2] > 50
creme = lambda p: p[0] > 150 and p[1] > 140 and p[2] > 110 and p[0] - p[2] < 60


def blocs_colonne(pred, x, y0, y1, trou=4):
    ys = [y for y in range(y0, y1) if pred(px[x, y])]
    out, cur = [], None
    for y in ys:
        if cur is None:
            cur = [y, y]
        elif y - cur[1] <= trou:
            cur[1] = y
        else:
            out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
            cur = [y, y]
    if cur:
        out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
    return out


def bbox(pred, x0, x1, y0, y1):
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                xs.append(x)
                ys.append(y)
    if not xs:
        return None
    return (min(xs), min(ys), max(xs), max(ys), max(xs) - min(xs) + 1,
            max(ys) - min(ys) + 1)


print("\n| id | categorie | bbox (x0,y0,x1,y1) | taille | % de la largeur | remplissage |")
print("|---|---|---|---|---|---|")

cartes = blocs_colonne(navy, 820, 390, 1600)
for i, (a, b, h) in enumerate([c for c in cartes if c[2] > 200], 1):
    xs = [x for x in range(150, 900)
          if all(abs(px[x, (a + b) // 2][k] - (26, 35, 51)[k]) < 14 for k in range(3))]
    print(f"| P{i}.carte | carte-bulle | ({xs[0]}, {a}, {xs[-1]}, {b}) | "
          f"{xs[-1]-xs[0]+1} x {h} | {100*(xs[-1]-xs[0]+1)/1080:.1f} % | "
          f"{px[(xs[0]+xs[-1])//2, (a+b)//2]} |")

for i, (y0, y1) in enumerate([(560, 760), (950, 1150), (1330, 1530)], 1):
    b = bbox(orr, 0, 210, y0, y1)
    print(f"| P{i}.avatar | medaillon | ({b[0]}, {b[1]}, {b[2]}, {b[3]}) | "
          f"{b[4]} x {b[5]} | {100*b[4]/1080:.1f} % | anneau or, fond bleu nuit |")

for i, (y0, y1) in enumerate([(385, 760), (770, 1150), (1150, 1540)], 1):
    b = bbox(orr, 845, 1080, y0, y1)
    larg = 0
    for y in range(b[1], b[1] + 160):
        xs = [x for x in range(845, 1080) if orr(px[x, y])]
        if xs and xs[-1] - xs[0] + 1 > larg:
            larg = xs[-1] - xs[0] + 1
    print(f"| P{i}.cadran | groupe cadran + libelles | ({b[0]}, {b[1]}, {b[2]}, {b[3]}) | "
          f"{b[4]} x {b[5]} | {100*b[4]/1080:.1f} % | disque or, diam. max {larg} px |")
print("| | | | | | *(P1 et P2 : la barre d'or du comptoir traverse la fenetre et"
      " gonfle la bbox ; P3, propre, donne la vraie emprise du groupe : 130 x 287)* |")

for lab, y0, y1 in [("bilan", 1540, 1720), ("cta", 1735, 2070)]:
    b = bbox(creme, 0, 1080, y0, y1)
    print(f"| pied.{lab} | plaque creme | ({b[0]}, {b[1]}, {b[2]}, {b[3]}) | "
          f"{b[4]} x {b[5]} | {100*b[4]/1080:.1f} % | "
          f"{px[(b[0]+b[2])//2, (b[1]+b[3])//2]} |")

print("\nRythme vertical de l'autorite (px, et % de 2102) :")
for lab, y in [("haut carte 1", 395), ("haut carte 2", 787), ("haut carte 3", 1167),
               ("bas carte 3", 1520), ("haut bilan", 1553), ("haut CTA", 1746),
               ("bas CTA", 2053)]:
    print(f"  {lab:14s} {y:4d}  {100*y/H:5.1f} %")
print("  pas des cartes :", 787 - 395, "et", 1167 - 787, "px")
print("  pas des medaillons d'avatar :", 991 - 611, "et", 1387 - 991, "px")
