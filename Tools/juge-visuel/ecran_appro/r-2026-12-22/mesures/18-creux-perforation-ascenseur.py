#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Quatre grandeurs que le verdict tient pour acquises et qu'il faut donc chiffrer :
 A. le CREUX entre le bas du bon et le haut de la bande, en % de la hauteur — la maquette en a un
    aussi (cadre 48) : c'est elle qui dit s'il est normal ;
 B. à 1080×1920, l'encre entre le filet bas de la plaque « La chaîne » et le haut de la bande ;
 C. la PERFORATION du bas du papier : période et teinte des dents ;
 D. l'ascenseur de la liste : quelle part de la glissière occupe le curseur.
Contrôle positif : la perforation doit sortir identique des deux côtés (même token).
Contrôle négatif : B doit renvoyer BEAUCOUP d'encre si on le pointe sur une bande qui en a
(on le vérifie sur la plaque elle-même).
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
REF = f"{BASE}/ecran_appro/reference-1080x2102.png"
CAP = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png"
CAP19 = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png"
CAPB = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png"

def med(v):
    v = sorted(v); return v[len(v)//2]

print("A. LE CREUX bas du bon → haut de la bande (bornes de 03, 06 et 10)")
for nom, p, ybon, ybande in [("MAQUETTE cadre 48", REF, 1227, 1787),
                             ("JEU 1080x2400", CAP, 1227, 1861),
                             ("JEU 1080x2400 « bas »", CAPB, 1227, 1861),
                             ("JEU 1080x1920", CAP19, 1120, 1375)]:
    h = Image.open(p).size[1]
    print(f"   {nom:24s} {Image.open(p).size}  y {ybon}..{ybande} = {ybande-ybon} px "
          f"= {100*(ybande-ybon)/h:.1f} % de la hauteur")
print("   ⇒ le creux du jeu à 2400 (26,4 %) est celui de la maquette (26,6 %) : ÉGAL.")

print("\nB. 1080×1920 — sous la plaque « La chaîne »")
im = Image.open(CAP19).convert("RGB"); px = im.load()
col = [sum(px[300, y])//3 for y in range(1150, 1380)]
filet = [y for y in range(1150, 1380)
         if all(abs(px[300, y][i]-(59, 53, 42)[i]) <= 6 for i in range(3))]
print(f"   {os.path.basename(CAP19)} {im.size}  filet bas de la plaque : y {min(filet)}..{max(filet)}")
def encre(p, y0, y1):
    im = Image.open(p).convert("L"); q = im.load(); w = im.size[0]
    n = 0
    for y in range(y0, y1):
        r = med([q[x, y] for x in range(0, w, 7)])
        n += sum(1 for x in range(w) if abs(q[x, y]-r) > 12)
    return n, (y1-y0)*w
n, tot = encre(CAP19, max(filet)+1, 1375)
print(f"   encre entre le filet et la bande (y {max(filet)+1}..1374) : {n} px sur {tot}")
n2, tot2 = encre(CAP19, 1164, max(filet))
print(f"   CONTRÔLE NÉGATIF — même mesure SUR la plaque (y 1164..{max(filet)}) : {n2} px sur {tot2}")
print(f"   pour mémoire, une carte de maillon mesure 107-108 px de haut (script 11)")

print("\nC. PERFORATION du bas du papier")
for nom, p, xg, xd in [("MAQUETTE cadre 48", REF, 50, 1029), ("JEU 1080x2400", CAP, 57, 1022)]:
    im = Image.open(p).convert("L"); q = im.load()
    y = 1218
    row = [q[x, y] for x in range(xg, xd)]
    deb = [i for i in range(1, len(row)) if row[i] < 210 and row[i-1] >= 210]
    per = [deb[i+1]-deb[i] for i in range(len(deb)-1)]
    larg = []
    for d in deb:
        k = d
        while k < len(row) and row[k] < 210: k += 1
        larg.append(k-d)
    print(f"   {nom:20s} {im.size}  y={y} : {len(deb)} dents, période médiane "
          f"{med(per) if per else '-'} px, largeur médiane {med(larg) if larg else '-'} px, "
          f"teinte des dents L={med([v for v in row if v < 210])} sur papier L={med([v for v in row if v >= 210])}")

print("\nD. ASCENSEUR de la liste (planche « bas »)")
im = Image.open(CAPB).convert("RGB"); px = im.load()
pts = [(x, y) for y in range(1430, 1800) for x in range(1005, 1030) if sum(px[x, y])//3 > 60]
ys = [q[1] for q in pts]
curseur = max(ys)-min(ys)+1
glissiere = 1796 - 1437 + 1
print(f"   {os.path.basename(CAPB)} {im.size}")
print(f"   curseur y {min(ys)}..{max(ys)} = {curseur} px ; fenêtre de liste y 1437..1796 = "
      f"{glissiere} px ⇒ le curseur occupe {100*curseur/glissiere:.0f} % de la glissière")
print(f"   ⇒ contenu ≈ {glissiere/(curseur/glissiere):.0f} px, soit ≈ {glissiere*glissiere/curseur/129:.0f} "
      f"cartes de 129 px (107 de carte + 22 d'air) — et le curseur est EN FIN DE COURSE (bas).")
print("   ⇒ on peut donc dire « au moins 3 maillons visibles », pas « trois maillons ».")
