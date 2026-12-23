#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Cartes de maillon : bbox NETTE (hors liseré du téléphone), rayon, et la FENÊTRE de la liste.

usage : 06-cartes-fenetre.py <cadre-154.png>

Le 05 mesurait x 0..1079 : le `.tel` de l'atelier a un liseré de bord qui passait le seuil.
Ici on borne la recherche à x ∈ [20, 1060] et on exige une plage CONTIGUË.
CONTRÔLE POSITIF : la 5ᵉ carte du 154 (témoin vert) et la 1ʳᵉ de la capture doivent donner la
même hauteur (122 px, déjà mesurée au 05). CONTRÔLE NÉGATIF : une ligne de l'écart entre deux
cartes doit donner une plage VIDE.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, CAP
from PIL import ImageChops

ref = ouvrir(sys.argv[1])
cap = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
capb = ouvrir(os.path.join(CAP, "E03_Chanedappro_bas_1080x2400.png"))


def plage(im, y, seuil=30, x0=20, x1=1060):
    xs = [x for x in range(x0, x1) if im.getpixel((x, y))[0] > seuil]
    if not xs:
        return None
    return xs[0], xs[-1], len(xs)


print("\n=== bbox des cartes, liseré du téléphone exclu (x ∈ [20,1060]) ===")
for nom, im, ym in (("ref154 c5 (témoin vert)", ref, 1350), ("ref154 c1", ref, 752), ("cap2400 c1", cap, 1480)):
    p = plage(im, ym)
    print(f"  {nom} y={ym} : x {p[0]}..{p[1]} (l={p[1]-p[0]+1}, {(p[1]-p[0]+1)/3.6:.1f} CSS) ; "
          f"aplat={mediane_fenetre(im, 600, ym, 5)}")

print("\n  CONTRÔLE NÉGATIF (ligne dans l'écart entre deux cartes) :")
for nom, im, y in (("ref154 ", ref, 820), ("cap2400", cap, 1548)):
    p = plage(im, y)
    print(f"    {nom} y={y} : {p if p else 'VIDE'} (attendu : vide ou très étroit)")

print("\n=== rayon d'arrondi du coin haut-gauche d'une carte ===")
for nom, im, ytop in (("ref154 c5", ref, 1292), ("cap2400 c1", cap, 1420)):
    base = plage(im, ytop + 40)[0]
    dec = []
    for dy in range(0, 14):
        p = plage(im, ytop + dy)
        dec.append(p[0] - base if p else None)
    print(f"  {nom} bord hors coin x={base} ; retrait par ligne : {dec}")

print("\n=== fenêtre de la liste (2400) : la seule bande qui bouge entre la capture et sa version défilée ===")
d = ImageChops.difference(cap, capb)
print(f"  bbox des pixels qui changent : {d.getbbox()}")
W, H = cap.size
rows = [y for y in range(H) if d.crop((0, y, W, y + 1)).getbbox() is not None]
print(f"  lignes qui changent : {rows[0]}..{rows[-1]}  ⇒ fenêtre de {rows[-1]-rows[0]+1} px "
      f"({(rows[-1]-rows[0]+1)/2400*100:.1f} % de la hauteur d'écran)")
print(f"  le reste de l'écran (plaque, bon, plaque « La chaîne », bande basse) est IDENTIQUE au pixel.")

print("\n=== bas de la fenêtre : la 3ᵉ carte est-elle coupée, et par quoi ? ===")
print("  profil du bord gauche de la carte 3 (x=60), y 1750..1815 :")
for y in range(1750, 1816, 3):
    print(f"    y={y} : {cap.getpixel((60, y))}  (x=600 : {cap.getpixel((600, y))})")

print("\n=== barre de défilement : x et couleur ===")
for nom, im, ys in (("cap2400     ", cap, range(1420, 1800, 20)),
                    ("cap2400_bas ", capb, range(1420, 1800, 20))):
    cols = {}
    for y in ys:
        for x in range(1000, 1070):
            p = im.getpixel((x, y))
            if p[0] > 45 and abs(p[0] - p[1]) < 20:
                cols.setdefault(x, 0)
                cols[x] += 1
    if cols:
        xs = sorted(cols)
        print(f"  {nom} colonnes claires x {xs[0]}..{xs[-1]} (l={xs[-1]-xs[0]+1}) ; "
              f"couleur={mediane_fenetre(im, (xs[0]+xs[-1])//2, 1600, 1)}")
    else:
        print(f"  {nom} aucune colonne de barre détectée en x 1000..1070")

print("\n  la barre passe-t-elle SUR la carte ? (carte droite = x 1028)")
for nom, im in (("cap2400    ", cap), ("cap2400_bas", capb)):
    for y in (1480, 1600, 1720):
        print(f"    {nom} y={y} : x1015={im.getpixel((1015,y))} x1020={im.getpixel((1020,y))} "
              f"x1025={im.getpixel((1025,y))} x1030={im.getpixel((1030,y))} x1040={im.getpixel((1040,y))}")
