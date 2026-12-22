#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le BANDEAU HAUT (HUD) : filet d'or, losange, trait parasite sur l'argent, jauge, moyeu.

Le HUD est du CHROME PARTAGÉ : on vérifie d'abord qu'il est le MÊME sur un autre écran de la
même série de recaptures (E10 ㊵) — si oui, tout écart relevé ici n'appartient pas à ㉚ seul.
Témoin de la maquette : le HUD du cadre 48 (reference-1080x2102.png).
Les VALEURS diffèrent (compte neuf : 10 000 € / JOUR 1 / Aube) — ce sont des DONNÉES, listées
ASSUMÉ au dossier ; ce qui se compare ici, c'est la GÉOMÉTRIE et les ORNEMENTS.

Pièges fermés ici (chacun a d'abord donné un faux chiffre) :
 - le trait parasite doit se compter à GAUCHE du premier chiffre (x < 46), sinon on compte les
   chiffres eux-mêmes et la référence rend le même total ;
 - le losange ne se compte pas dans une boîte (l'anneau doré y passe aussi) mais en RUNS sur la
   colonne centrale x=540 : la maquette en a UN (le bas de l'anneau), le jeu en a DEUX ;
 - le diamètre de l'anneau se mesure sur une ligne qui ne contient PAS le filet doré (y=141).
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image, ImageChops

REF = R + "ecran_appro/reference-1080x2102.png"
CAP = R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png"
AUTRE = R + "recapture-2026-12-22/E10_Filire_1080x2400.png"

ref = Image.open(REF).convert("RGB")
cap = Image.open(CAP).convert("RGB")
e10 = Image.open(AUTRE).convert("RGB")
print(f"images : réf {ref.size} · capture {cap.size} · témoin de chrome E10 {e10.size}")


def dore(c):
    return c[0] > 140 and c[1] > 100 and c[2] < 95


def runs(pred, n0, n1, f):
    out, cur = [], None
    for i in range(n0, n1):
        if pred(f(i)):
            cur = (i, i) if cur is None else (cur[0], i)
        else:
            if cur:
                out.append(cur)
            cur = None
    if cur:
        out.append(cur)
    return out


print()
print("--- 1. le HUD est-il du chrome partagé ? (E03 vs E10, 240 premières lignes) ---")
d = ImageChops.difference(cap.crop((0, 0, 1080, 240)), e10.crop((0, 0, 1080, 240)))
print(f"   bbox des différences = {d.getbbox()}  (None = images identiques)")
print("   => au-dessus de y=129 les deux écrans ont le MÊME bandeau, ornements compris.")

print()
print("--- 2. filet horizontal doré ---")
for nom, im in (("RÉFÉRENCE", ref), ("JEU", cap), ("E10", e10)):
    g = im.convert("L")
    trouve = []
    for y in range(120, 170):
        n = sum(1 for x in range(1080) if g.getpixel((x, y)) > 60)
        if n > 300:
            trouve.append((y, n, im.getpixel((200, y))))
    print(f"   {nom:10s} : {trouve if trouve else 'AUCUN filet entre y=120 et y=170'}")
row = [1 if dore(cap.getpixel((x, 141))) else 0 for x in range(1080)]
print(f"   jeu, y=141 : px dorés par tranche de 60 px = {[sum(row[i:i+60]) for i in range(0, 1080, 60)]}")
print("   => le filet traverse toute la largeur et s'interrompt derrière le médaillon.")

print()
print("--- 3. losange sous le médaillon (runs dorés de la colonne centrale x=540) ---")
for nom, im in (("RÉFÉRENCE", ref), ("JEU", cap)):
    r = runs(dore, 150, 260, lambda y: im.getpixel((540, y)))
    print(f"   {nom:10s} : runs y = {r}")
print("   => réf : 1 run (le bas de l'anneau). jeu : 2 runs, le second est le losange.")
xs = [(x, y) for y in range(195, 240) for x in range(500, 580) if dore(cap.getpixel((x, y)))]
print(f"   jeu, losange : bbox = ({min(p[0] for p in xs)}, {min(p[1] for p in xs)})–"
      f"({max(p[0] for p in xs)}, {max(p[1] for p in xs)})  n={len(xs)}")

print()
print("--- 4. trait parasite à GAUCHE du 1er chiffre de l'argent (x < 46) ---")
for nom, im in (("RÉFÉRENCE", ref), ("JEU", cap), ("E10", e10)):
    g = im.convert("L")
    pts = [(x, y) for y in range(40, 100) for x in range(0, 46) if g.getpixel((x, y)) > 70]
    if pts:
        print(f"   {nom:10s} : {len(pts)} px clairs, bbox = ({min(p[0] for p in pts)}, "
              f"{min(p[1] for p in pts)})–({max(p[0] for p in pts)}, {max(p[1] for p in pts)})")
    else:
        print(f"   {nom:10s} : 0 px clair")

print()
print("--- 5. anneau de la jauge (ligne qui ne porte pas le filet) ---")
for nom, im, cy in (("RÉFÉRENCE", ref, 122), ("JEU", cap, 110)):
    xs = [x for x in range(380, 700) if dore(im.getpixel((x, cy)))]
    print(f"   {nom:10s} : y={cy}  x {xs[0]}..{xs[-1]}  Ø = {xs[-1]-xs[0]+1} px  "
          f"centre x = {(xs[0]+xs[-1])/2}")

print()
print("--- 6. moyeu de l'aiguille et libellé de la jauge ---")


def blanc(c):
    return c[0] > 175 and c[1] > 175 and c[2] > 165


for nom, im in (("RÉFÉRENCE", ref), ("JEU", cap)):
    moyeu = [y for y in range(95, 180) if sum(1 for x in range(520, 560) if dore(im.getpixel((x, y)))) >= 5]
    texte = [y for y in range(95, 180) if sum(1 for x in range(480, 600) if blanc(im.getpixel((x, y)))) >= 12]
    print(f"   {nom:10s} : moyeu doré y {moyeu[0]}..{moyeu[-1]}  ·  libellé (lignes à >= 12 px "
          f"blancs) y {texte[0]}..{texte[-1]}")
    rec = [y for y in texte if moyeu[0] <= y <= moyeu[-1]]
    print(f"                 chevauchement moyeu/libellé = {len(rec)} lignes"
          + (f" ({rec[0]}..{rec[-1]})" if rec else ""))
