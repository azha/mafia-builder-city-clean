#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Trois choses que le reste des scripts ne couvre pas :
 A. le HUD est-il le MÊME que sur une autre planche de la série (donc du chrome partagé) ;
 B. la barre d'onglets du jeu (la maquette la coupe au bord du cadre : fiche sans homologue) ;
 C. les contrastes des petits textes, et l'écart « bas du bon → haut du panneau » 1920 vs « bas ».
"""
from PIL import Image, ImageChops
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
P = f"{BASE}/planches-client2-2026-12-22"
CAP = f"{P}/E03_Chanedappro_1080x2400.png"
CAPB = f"{P}/E03_Chanedappro_bas_1080x2400.png"
CAP19 = f"{P}/E03_Chanedappro_1080x1920.png"

def med(v):
    v = sorted(v); return v[len(v)//2]
def lin(c):
    c /= 255.0
    return c/12.92 if c <= 0.04045 else ((c+0.055)/1.055)**2.4
def lum(c): return 0.2126*lin(c[0]) + 0.7152*lin(c[1]) + 0.0722*lin(c[2])
def contraste(a, b):
    la, lb = lum(a), lum(b); hi, lo = max(la, lb), min(la, lb)
    return (hi+0.05)/(lo+0.05)

print("A. LE HUD EST-IL PARTAGÉ ? — y 0..230 de ㉚ contre d'autres écrans de la même série")
a = Image.open(CAP).convert("RGB").crop((0, 0, 1080, 230))
for autre in ["E05_Loi_1080x2400.png", "E07_Boutique_1080x2400.png", "E02_Carnet_1080x2400.png"]:
    q = f"{P}/{autre}"
    if not os.path.exists(q): print(f"   {autre} : absent"); continue
    b = Image.open(q).convert("RGB")
    print(f"   {autre} {b.size}", end="  ")
    b = b.crop((0, 0, 1080, 230))
    d = ImageChops.difference(a, b).convert("L")
    n = sum(1 for v in d.getdata() if v > 8)
    print(f"→ {n} px diffèrent de ㉚ sur 248400 ({100*n/248400:.2f} %)")

print("\nB. BARRE D'ONGLETS (jeu) — la maquette la coupe à y 2070-2102 : pas d'homologue")
im = Image.open(CAP).convert("RGB"); px = im.load()
print(f"   image {im.size}  barre : y 2152..2400 (hauteur 249 px)")
# un médaillon d'onglet : on le CENTRE d'abord (le premier jet prenait la bbox « trait + libellé
# EMPIRE », donc un centre 27 px trop bas, et comptait le trait du cercle comme une icône).
row = [(x, sum(px[x, 2242])//3) for x in range(150, 380)]
fond = min(v for _, v in row); clair = [x for x, v in row if v > fond+6]
cx = (min(clair)+max(clair))//2; r = (max(clair)-min(clair))//2
col = [(y, sum(px[cx, y])//3) for y in range(2170, 2330)]
f2 = min(v for _, v in col); cl = [y for y, v in col if v > f2+6]
cy = (min(cl)+max(cl))//2
print(f"   médaillon « EMPIRE » : centre ({cx}, {cy}), rayon {r} px (Ø {2*r} px), fond L={fond}")
rr = r - 14
bords = sum(1 for y in range(cy-rr, cy+rr) for x in range(cx-rr, cx+rr)
            if (x-cx)**2 + (y-cy)**2 < rr*rr
            and abs(sum(px[x, y])//3 - sum(px[x+2, y])//3) > 8)
print(f"   sauts de luminance > 8/255 dans le disque de rayon {rr} px : {bords} "
      f"→ {'une icône' if bords > 40 else 'AUCUNE icône : un dégradé radial nu'}")

print("\nC1. CONTRASTES DES PETITS TEXTES (doctrine : ≥ 4,5:1)")
def encre_max(p, x, y, dx=20, dy=10, sombre=False):
    im = Image.open(p).convert("RGB"); q = im.load()
    f = (min if sombre else max)
    return f([q[x+i, y+j] for j in range(-dy, dy+1) for i in range(-dx, dx+1)], key=sum)
def fen(p, x, y, r=5):
    im = Image.open(p).convert("RGB"); q = im.load()
    g = lambda i: med([q[x+a, y+b][i] for b in range(-r, r+1) for a in range(-r, r+1)])
    return (g(0), g(1), g(2))
REF = f"{BASE}/ecran_appro/reference-1080x2102.png"
CAS = [
    ("« À QUOI ÇA SERT » sur le papier", REF, (200, 780), (540, 740), True,
     CAP, (200, 892), (540, 840)),
    ("« ça part du compte… » sur la bande", REF, (700, 1991), (540, 1960), False,
     CAP, (700, 2045), (540, 2015)),
    ("sous-titre d'écran sur la plaque", REF, (300, 553), (540, 450), False,
     CAP, (300, 625), (540, 520)),
]
for lib, pa, ta, fa, sombre, pb, tb, fb in CAS:
    ea, fonda = encre_max(pa, *ta, sombre=sombre), fen(pa, *fa)
    eb, fondb = encre_max(pb, *tb, sombre=sombre), fen(pb, *fb)
    print(f"   {lib}")
    print(f"      maquette encre {ea} fond {fonda} → {contraste(ea, fonda):5.2f}:1")
    print(f"      jeu      encre {eb} fond {fondb} → {contraste(eb, fondb):5.2f}:1")

print("\nC2. ÉCART « bas du papier du bon → haut du panneau La chaîne » (jeu)")
for nom, p, ybon in [("1080x1920", CAP19, 1119), ("1080x2400 bas", CAPB, 1226)]:
    im = Image.open(p).convert("RGB"); q = im.load()
    y = ybon + 2
    while y < im.size[1] and not (abs(q[540, y][0]-28) <= 4 and abs(q[540, y][1]-28) <= 4
                                  and abs(q[540, y][2]-22) <= 4):
        y += 1
    print(f"   {nom} {im.size} : bas du papier y={ybon}, haut de la plaque du panneau y={y}"
          f"  → écart {y-ybon} px")
