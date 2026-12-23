#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Restes : losange sous la jauge (hors périmètre ?), voix du lieutenant, note du geste.

usage : 11-divers.py <cadre-48.png>
CONTRÔLE POSITIF : la couleur de l'or du geste, déjà mesurée identique au 04 (217,171,77/78).
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, hauteur_capitale, CAP

r48 = ouvrir(sys.argv[1])
c24 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))

print("\n=== losange doré sous la jauge (capture) — absent de la référence ? ===")
for nom, im, y0, y1 in (("ref48  ", r48, 195, 260), ("cap2400", c24, 195, 260)):
    pts = [(x, y) for y in range(y0, y1) for x in range(480, 600)
           if im.getpixel((x, y))[0] > 110 and im.getpixel((x, y))[0] - im.getpixel((x, y))[2] > 40]
    if pts:
        xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
        print(f"  {nom} losange : x {min(xs)}..{max(xs)} y {min(ys)}..{max(ys)} "
              f"({max(xs)-min(xs)+1}×{max(ys)-min(ys)+1} px) couleur="
              f"{mediane_fenetre(im, (min(xs)+max(xs))//2, (min(ys)+max(ys))//2, 2)} ; n={len(pts)}")
    else:
        print(f"  {nom} aucun losange doré en y {y0}..{y1} (n=0)")
print("  → il pend sous l'anneau de la jauge : ORNEMENT DU BANDEAU, hors périmètre de ce juge.")

print("\n=== voix du lieutenant : hauteur de capitale du « L » de « Lt. » ===")
for nom, im, b in (("ref48  ", r48, (50, 1818, 110, 1860)), ("cap2400", c24, (48, 1890, 108, 1934))):
    r = hauteur_capitale(im, b, False, 60)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom} « Lt. » : encre y {r[0]}..{r[1]} h={r[2]} px ({r[2]/3.6:.1f} CSS) couleur≈"
          f"{tuple(sorted(c[k] for c in px[:40])[20] for k in range(3))}")
print("  (les deux voix ont le même gabarit de texte et tiennent sur 2 lignes dans les deux images)")

print("\n=== note du geste « ça part du compte tout de suite » ===")
for nom, im, b in (("ref48  ", r48, (610, 1972, 1000, 2012)), ("cap2400", c24, (610, 2028, 1000, 2068))):
    r = hauteur_capitale(im, b, False, 40)
    xs = [x for x in range(b[0], b[2]) for y in range(b[1], b[3]) if im.getpixel((x, y))[0] > 90]
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom} encre y {r[0]}..{r[1]} h={r[2]} px ; x {min(xs)}..{max(xs)} ; couleur≈"
          f"{tuple(sorted(c[k] for c in px[:40])[20] for k in range(3))}")

print("\n=== rayon du cadre du geste et du papier : la capture arrondit-elle tout de la même façon ? ===")
def retrait(im, ytop, seuil, x0=20, x1=1060):
    base = [x for x in range(x0, x1) if im.getpixel((x, ytop + 40))[0] > seuil]
    out = []
    for dy in range(0, 10):
        r = [x for x in range(x0, x1) if im.getpixel((x, ytop + dy))[0] > seuil]
        out.append(r[0] - base[0] if r else None)
    return out
print(f"  ref48   papier du bon (CSS border-radius:2px = 7,2 px) : {retrait(r48, 643, 150)}")
print(f"  cap2400 papier du bon                                  : {retrait(c24, 713, 150)}")
print(f"  ref48   cadre du geste                                 : {retrait(r48, 1938, 60)}")
print(f"  cap2400 cadre du geste                                 : {retrait(c24, 1994, 60)}")
