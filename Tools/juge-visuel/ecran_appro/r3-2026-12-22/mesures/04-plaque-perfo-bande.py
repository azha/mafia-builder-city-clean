#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Plaque de titre, perforation du bon, fond derrière le bon, bande basse (voix + geste).

usage : 04-plaque-perfo-bande.py <cadre-48.png>
Ancrages : zone bon  cap_y = ref_y + 70 ; bande basse  ancrée sur son PROPRE haut (ref 1780 / cap 1854).
CONTRÔLE POSITIF : l'aplat du papier (239,231,214) des deux côtés ; la hauteur de la perforation (18 px).
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, hauteur_capitale, CAP

ref = ouvrir(sys.argv[1])
cap = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))

print("\n=== perforation basse : dents (crème foncé 203,191,164 sur papier 239,231,214) ===")
for nom, im, y, xg, xd in (("ref48  ", ref, 1215, 50, 1030), ("cap2400", cap, 1116, 51, 1029)):
    dent = [x for x in range(xg, xd) if im.getpixel((x, y))[0] < 225]
    seg, cur = [], []
    for x in dent:
        if cur and x - cur[-1] > 1:
            seg.append(cur); cur = []
        cur.append(x)
    if cur: seg.append(cur)
    col = mediane_fenetre(im, seg[3][len(seg[3]) // 2], y, 2)
    print(f"  {nom} y={y} : {len(seg)} dents ; largeur={len(seg[3])} px ; période={seg[4][0]-seg[3][0]} px ; "
          f"1re x={seg[0][0]} ; dernière finit x={seg[-1][-1]} ; couleur={col}")
    # hauteur de la bande de perforation
    ys = [yy for yy in range(y - 40, y + 40) if im.getpixel((seg[3][0] + 1, yy))[0] < 225]
    print(f"          bande de perforation : y {ys[0]}..{ys[-1]} (h={ys[-1]-ys[0]+1} px)")

print("\n=== plaque de titre ===")
# ref : plaque y 434..? ; cap : 504..?
for nom, im, y0 in (("ref48  ", ref, 434), ("cap2400", cap, 504)):
    print(f"  {nom} aplat de la plaque (x=540) : y0+20 {mediane_fenetre(im, 540, y0+20, 6)} ; "
          f"y0+120 {mediane_fenetre(im, 60, y0+120, 5)}")
for nom, im, b in (("ref48   titre  ", ref, (50, 470, 960, 530)), ("cap2400 titre  ", cap, (50, 540, 960, 600))):
    r = hauteur_capitale(im, b, False, 60)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px ({r[2]/3.6:.1f} CSS) couleur≈"
          f"{tuple(sorted(c[k] for c in px[:60])[30] for k in range(3))}")
for nom, im, b in (("ref48   sous-titre", ref, (50, 540, 960, 580)), ("cap2400 sous-titre", cap, (50, 610, 960, 650))):
    r = hauteur_capitale(im, b, False, 40)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px couleur≈"
          f"{tuple(sorted(c[k] for c in px[:60])[30] for k in range(3))}")

print("\n=== bord gauche du titre et du papier (gouttière) ===")
for nom, im, ytitre in (("ref48  ", ref, 500), ("cap2400", cap, 570)):
    xs = [x for x in range(0, 300) for y in range(ytitre - 20, ytitre + 30) if im.getpixel((x, y))[0] > 140]
    print(f"  {nom} 1er px clair du titre x={min(xs)} ({min(xs)/3.6:.1f} CSS)")

print("\n=== fond derrière / sous le bon (décor de scène) ===")
for nom, im, pts in (("ref48  ", ref, [(60, 1240), (540, 1400), (900, 1600), (540, 1750)]),
                     ("cap2400", cap, [(60, 1141), (540, 1150), (900, 1160), (540, 1830)])):
    print(f"  {nom} " + " ".join(f"({x},{y})={mediane_fenetre(im, x, y, 4)}" for x, y in pts))

print("\n=== bande basse : haut, aplat, filet, voix, geste ===")
ANCRE = {"ref48  ": 1780, "cap2400": 1854}
for nom, im in (("ref48  ", ref), ("cap2400", cap)):
    a = ANCRE[nom]
    print(f"  {nom} haut de bande y={a} ; aplat (x=540,y=a+30) {mediane_fenetre(im, 540, a+30, 5)} ; "
          f"filet (y=a..a+3) {mediane_fenetre(im, 540, a+1, 0)}")
# voix du lieutenant
for nom, im, b in (("ref48   voix ", ref, (50, 1818, 1000, 1870)), ("cap2400 voix ", cap, (50, 1892, 1000, 1944))):
    r = hauteur_capitale(im, b, False, 60)
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px ({r[2]/3.6:.1f} CSS)")
# cadre du geste
for nom, im, y0, y1 in (("ref48  ", ref, 1930, 2060), ("cap2400", cap, 1986, 2116)):
    xs = [x for x in range(0, 1080) if im.getpixel((x, (y0 + y1) // 2))[0] > 60]
    bord = [x for x in range(0, 1080) if im.getpixel((x, y0 + 8))[0] > 60]
    ys = [y for y in range(y0 - 20, y1 + 40) if im.getpixel((100, y))[0] > 60]
    print(f"  {nom} cadre EN COMMANDER : x {bord[0]}..{bord[-1]} (l={bord[-1]-bord[0]+1}) ; "
          f"y {ys[0]}..{ys[-1]} (h={ys[-1]-ys[0]+1}) ; bord={mediane_fenetre(im, 540, ys[0]+1, 0)} ; "
          f"intérieur={mediane_fenetre(im, 700, (ys[0]+ys[-1])//2, 5)}")
for nom, im, b in (("ref48   'EN COMMANDER'", ref, (88, 1975, 460, 2015)),
                   ("cap2400 'EN COMMANDER'", cap, (88, 2030, 460, 2070))):
    r = hauteur_capitale(im, b, False, 60)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px ({r[2]/3.6:.1f} CSS) or≈"
          f"{tuple(sorted(c[k] for c in px[:60])[30] for k in range(3))}")
