#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Autre résolution (1080×1920) + couche globale (palette, luminance, densité) + contrastes.

usage : 08-1920-global.py <cadre-48.png> <cadre-154.png>

CONTRÔLE POSITIF : les grandeurs exprimées en % de la LARGEUR doivent être les mêmes à 1920 et
à 2400 (même largeur de 1080 px) ; CONTRÔLE NÉGATIF : les grandeurs en % de la HAUTEUR, elles,
doivent différer — sinon le script compare deux fois la même image.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, CAP
from PIL import ImageChops

r48 = ouvrir(sys.argv[1])
r154 = ouvrir(sys.argv[2])
c24 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
c19 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x1920.png"))
c19b = ouvrir(os.path.join(CAP, "E03_Chanedappro_bas_1080x1920.png"))

print("\n=== 1920 : repères en px et en % de la largeur (1080) ===")
clair = lambda p: p[0] > 180 and p[1] > 170 and p[2] > 140
for nom, im, y in (("cap2400", c24, 770), ("cap1920", c19, 646)):
    xs = [x for x in range(im.size[0]) if clair(im.getpixel((x, y)))]
    print(f"  {nom} papier du bon y={y} : x {xs[0]}..{xs[-1]} l={xs[-1]-xs[0]+1} "
          f"({(xs[-1]-xs[0]+1)/1080*100:.2f} % de la largeur)")
for nom, im, y in (("cap2400", c24, 1480), ("cap1920", c19, 1310)):
    xs = [x for x in range(20, 1060) if im.getpixel((x, y))[0] > 30]
    print(f"  {nom} carte de maillon y={y} : x {xs[0]}..{xs[-1]} l={xs[-1]-xs[0]+1} "
          f"({(xs[-1]-xs[0]+1)/1080*100:.2f} % de la largeur)")

print("\n=== 1920 : rien hors cadre, rien coupé par le bord de l'écran ===")
for nom, im in (("cap1920    ", c19), ("cap1920_bas", c19b)):
    W, H = im.size
    g = im.convert("L")
    bord_g = max(g.getpixel((0, y)) for y in range(H))
    bord_d = max(g.getpixel((W - 1, y)) for y in range(H))
    bord_b = max(g.getpixel((x, H - 1)) for x in range(W))
    print(f"  {nom} luminance max sur le bord gauche={bord_g} droit={bord_d} bas={bord_b} "
          f"(un contenu qui déborde laisserait un pixel clair collé au bord)")

print("\n=== 1920 : la fenêtre qui défile, et ce qui reste fixe ===")
d = ImageChops.difference(c19, c19b)
W, H = c19.size
rows = [y for y in range(H) if d.crop((0, y, W, y + 1)).getbbox() is not None]
print(f"  bbox des pixels qui changent : {d.getbbox()}")
print(f"  lignes {rows[0]}..{rows[-1]} ⇒ fenêtre de {rows[-1]-rows[0]+1} px "
      f"({(rows[-1]-rows[0]+1)/1920*100:.1f} % de l'écran)")
print(f"  ⇒ à 1920 c'est TOUT le corps sous la plaque de titre qui défile (le bon y compris),")
print(f"    alors qu'à 2400 seule la liste des maillons bouge (473 px, sous la plaque « La chaîne »).")

print("\n=== cartes de maillon VISIBLES avant tout geste ===")
def cartes_visibles(im, y0, y1):
    ys = [y for y in range(y0, y1) if im.getpixel((60, y))[0] > 30]
    grp, cur = [], []
    for y in ys:
        if cur and y - cur[-1] > 2:
            grp.append(cur); cur = []
        cur.append(y)
    if cur: grp.append(cur)
    return [(g[0], g[-1]) for g in grp if len(g) > 20]
print(f"  ref154 (maquette, liste entière)   : {len(cartes_visibles(r154, 650, 1450))} cartes de 5")
v24 = cartes_visibles(c24, 1380, 1850)
v19 = cartes_visibles(c19, 1230, 1380)
print(f"  cap2400 avant geste : {len(v24)} cartes visibles  " +
      ", ".join(f"h={b-a+1}" for a, b in v24) + "  (la pleine hauteur est 122 px)")
print(f"  cap1920 avant geste : {len(v19)} carte(s) visible(s)  " +
      ", ".join(f"h={b-a+1}" for a, b in v19) + "  (la pleine hauteur est 122 px)")
print(f"  cap1920 après geste : {len(cartes_visibles(c19b, 600, 1370))} cartes visibles")

print("\n=== 1920 défilé : l'intitulé « LES MAILLONS » passe sous la plaque de titre ===")
ys = [y for y in range(560, 610) if any(c19b.getpixel((x, y))[0] > 80 for x in range(53, 302))]
print(f"  encre de « LES MAILLONS » visible aux y {ys[0]}..{ys[-1]} (h={ys[-1]-ys[0]+1} px) ; "
      f"à 2400 non défilé elle fait 19 px ⇒ {'TRONQUÉE' if ys[-1]-ys[0]+1 < 17 else 'entière'}")
print(f"  bas de la plaque de titre à 1920 : y=576 (frontière mesurée au 01)")

print("\n=== barre de défilement à 1920 ===")
for nom, im in (("cap1920    ", c19), ("cap1920_bas", c19b)):
    trouve = []
    for y in range(600, 1360, 10):
        for x in range(1040, 1080):
            if im.getpixel((x, y))[0] > 60:
                trouve.append(x)
    if trouve:
        print(f"  {nom} barre en x {min(trouve)}..{max(trouve)} (gouttière, hors des cartes) ; "
              f"couleur={mediane_fenetre(im, (min(trouve)+max(trouve))//2, 900, 1)}")
    else:
        print(f"  {nom} aucune barre en x 1040..1080")

print("\n=== couche globale : palette dominante (quantification à 16 couleurs) ===")
for nom, im, boite in (("ref48  corps ", r48, (0, 434, 1080, 1780)),
                       ("cap2400 corps", c24, (0, 504, 1080, 1854)),
                       ("ref154 corps ", r154, (0, 434, 1080, 2102))):
    z = im.crop(boite).quantize(colors=8, method=2)
    pal = z.getpalette()
    tot = boite[2] * (boite[3] - boite[1])
    cols = sorted(z.getcolors(), reverse=True)[:5]
    print(f"  {nom} " + "  ".join(f"{tuple(pal[i*3:i*3+3])}:{n/tot*100:.1f}%" for n, i in cols))

print("\n=== couche globale : luminance moyenne et densité d'encre ===")
for nom, im, boite in (("ref48  corps ", r48, (0, 434, 1080, 1780)),
                       ("cap2400 corps", c24, (0, 504, 1080, 1854))):
    g = im.convert("L").crop(boite)
    d = list(g.getdata())
    print(f"  {nom} luminance moyenne={sum(d)/len(d):.1f} ; "
          f"part > 60 (« encre claire ») = {sum(1 for v in d if v > 60)/len(d)*100:.1f} % ; "
          f"part > 150 (papier/or) = {sum(1 for v in d if v > 150)/len(d)*100:.1f} %")

print("\n=== contrastes (doctrine : ≥ 3:1 grands textes, ≥ 4,5:1 petits) ===")
def lum(c):
    def f(v):
        v /= 255
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])
def ratio(a, b):
    la, lb = lum(a), lum(b)
    return (max(la, lb) + .05) / (min(la, lb) + .05)
cas = [
    ("titre d'écran (240,223,196) / plaque (28,28,22)", (240, 223, 196), (28, 28, 22)),
    ("sous-titre (154,143,120) / plaque (28,28,22)", (154, 143, 120), (28, 28, 22)),
    ("« LES MAILLONS » (138,128,105) / fond (20,18,17)", (138, 128, 105), (20, 18, 17)),
    ("libellé du bon (114,101,83) / papier (239,231,214)", (114, 101, 83), (239, 231, 214)),
    ("« BON DE COMMANDE » (112,102,86) / papier", (112, 102, 86), (239, 231, 214)),
    ("valeur sombre (42,34,22) / papier", (42, 34, 22), (239, 231, 214)),
    ("valeur rouge (168,64,46) / papier", (168, 64, 46), (239, 231, 214)),
    ("nom de maillon (239,230,212) / carte (34,28,28)", (239, 230, 212), (34, 28, 28)),
    ("« Rien ne bloque » (143,181,154) / carte (34,28,28)", (143, 181, 154), (34, 28, 28)),
    ("« EN COMMANDER » (217,171,77) / cadre (34,28,13)", (217, 171, 77), (34, 28, 13)),
]
for nom, a, b in cas:
    print(f"  {ratio(a,b):5.2f}:1  {nom}")
