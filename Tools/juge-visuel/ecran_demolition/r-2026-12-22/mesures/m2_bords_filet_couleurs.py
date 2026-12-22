#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m2 — bords X des blocs (hors liseré du telephone), filet haut de la bande basse,
luminance du decor, couleurs d'accent et contrastes.
Controle positif : le fond de plaque de la bande basse doit etre #141a21 (20,26,33) des deux cotes.
Controle negatif : le chiffre du compteur (rouge en ref, vert en jeu) DOIT differer de famille.
"""
from PIL import Image

REF = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/reference-sites-1080x2102.png"
CAP = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E06_Dmolition_1080x2400.png"


def ouvre(p):
    im = Image.open(p).convert("RGB")
    print(f"ouvert {p.split('/')[-1]} taille={im.size[0]}x{im.size[1]}")
    return im


def med_fen(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(p[i] for p in pts)[len(pts) // 2] for i in range(3))


def bords(im, y, xa, xb, fond, seuil=8):
    px = im.load()
    xs = [x for x in range(xa, xb) if max(abs(px[x, y][i] - fond[i]) for i in range(3)) >= seuil]
    return (min(xs), max(xs), max(xs) - min(xs) + 1) if xs else None


def lumrel(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lumrel(a), lumrel(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


ref, cap = ouvre(REF), ouvre(CAP)

print("\n-- bords X des blocs (fond de panneau echantillonne a x=12/ref, x=12/cap) --")
fr = ref.load()[12, 1150]
fc = cap.load()[12, 1080]
print(f"  fond panneau  REF={fr}  CAP={fc}")
for nom, im, y, fond in [
    ("REF carte site 1 (milieu y=1150)", ref, 1150, fr),
    ("CAP carte site 1 (milieu y=1080)", cap, 1080, fc),
    ("REF carte compteur (y=700)", ref, 700, fr),
    ("CAP carte compteur (y=830)", cap, 830, fc),
]:
    print(f"  {nom:36s} -> {bords(im, y, 6, 1074, fond)}")

print("\n  CTA (fond = plaque de la bande basse)")
pr = ref.load()[12, 1870]
pc = cap.load()[12, 2130]
print(f"  fond plaque   REF={pr}  CAP={pc}")
print(f"  REF CTA (y=1970) -> {bords(ref, 1970, 6, 1074, pr)}")
print(f"  CAP CTA (y=2020) -> {bords(cap, 2020, 6, 1074, pc)}")

print("\n-- filet haut de la bande basse : mediane de chaque ligne sur x=[200,880] --")
for nom, im, y0, y1 in [("REF", ref, 1735, 1765), ("CAP", cap, 1900, 1935)]:
    print(f"  {nom}")
    for y in range(y0, y1):
        print(f"    y={y}  {med_fen(im, 200, y, 880, y + 1)}")

print("\n-- decor (bande haute, hors HUD) : mediane + ecart max-min de luminance --")
for nom, im, y0, y1 in [("REF", ref, 230, 420), ("CAP", cap, 260, 490)]:
    px = im.load()
    vals = [sum(px[x, y]) / 3 for y in range(y0, y1, 4) for x in range(20, 1060, 8)]
    print(f"  {nom} y=[{y0},{y1}] mediane={med_fen(im, 20, y0, 1060, y1)} "
          f"L_min={min(vals):.1f} L_max={max(vals):.1f} etendue={max(vals)-min(vals):.1f}")

print("\n-- couleurs d'aplat et d'accent --")
cibles = [
    ("fond panneau", ref, (300, 1000, 500, 1010), cap, (300, 930, 500, 940)),
    ("remplissage carte site", ref, (600, 1100, 800, 1120), cap, (600, 1030, 800, 1050)),
    ("bord carte site (haut)", ref, (600, 1070, 800, 1073), cap, (600, 996, 800, 999)),
    ("plaque bande basse", ref, (300, 1850, 700, 1880), cap, (300, 2110, 700, 2140)),
    ("remplissage CTA", ref, (700, 1930, 900, 1960), cap, (680, 1970, 880, 2000)),
    ("bord CTA (haut)", ref, (400, 1904, 700, 1907), cap, (400, 1954, 700, 1957)),
]
for nom, ia, ba, ib, bb in cibles:
    a, b = med_fen(ia, *ba), med_fen(ib, *bb)
    print(f"  {nom:26s} REF={a}  CAP={b}  delta={tuple(b[i]-a[i] for i in range(3))}")

print("\n-- textes d'accent : pixel le plus sature de la zone + contraste sur le fond de carte --")
def plus_vif(im, x0, y0, x1, y1):
    px = im.load()
    best, bs = None, -1
    for y in range(y0, y1):
        for x in range(x0, x1):
            c = px[x, y]
            s = sum(c)
            if s > bs:
                bs, best = s, c
    return best

zones = [
    ("REF 'quelqu'un y travaille'", ref, (755, 1290, 995, 1320), (35, 37, 32)),
    ("CAP 'quelqu'un y travaille'", cap, (760, 1060, 1000, 1090), (34, 38, 34)),
    ("REF 'libre'", ref, (940, 1125, 1000, 1155), (35, 37, 32)),
    ("CAP 'libre'", cap, (945, 1240, 1005, 1270), (34, 38, 34)),
    ("REF sous-ligne de carte", ref, (90, 1150, 500, 1180), (35, 37, 32)),
    ("CAP sous-ligne de carte", cap, (85, 1085, 500, 1115), (34, 38, 34)),
    ("REF chiffre compteur", ref, (96, 716, 130, 755), (35, 37, 32)),
    ("CAP chiffre compteur", cap, (88, 810, 125, 851), (34, 38, 34)),
]
for nom, im, box, fond in zones:
    c = plus_vif(im, *box)
    print(f"  {nom:30s} {c}  contraste/{fond} = {contraste(c, fond):.2f}:1")
