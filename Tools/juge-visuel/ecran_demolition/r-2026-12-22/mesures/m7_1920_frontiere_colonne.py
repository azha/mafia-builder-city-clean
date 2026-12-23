#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m7 — ce que les scripts precedents n'avaient PAS mesure :
(a) geometrie des cartes de site en 1080x1920 (les deux captures) — m3(b) n'avait tourne qu'en 2400 ;
(b) extension X reelle du filet de la bande basse, prise SUR le filet (y=1748), pas sur un bord de carte ;
(c) contraste de la frontiere haut-de-bande (filet/panneau en ref, plaque/panneau en jeu) ;
(d) ascenseur : colonne de droite x=[1055,1079] aux trois captures ;
(e) colonne de texte de la carte compteur (premier x d'encre du titre et du chiffre).
Controle positif : la carte compteur, elle, doit garder sa hauteur d'une resolution a l'autre.
Controle negatif : (d) doit trouver l'ascenseur en 1920 et RIEN en 2400 — sinon il ne mesure rien.
"""
from PIL import Image

S = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/"
P = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
IM = {"REF149": S + "reference-sites-1080x2102.png",
      "CAP2400": P + "E06_Dmolition_1080x2400.png",
      "CAP1920": P + "E06_Dmolition_1080x1920.png",
      "CAPBAS1920": P + "E06_Dmolition_bas_1080x1920.png"}
o = {}
for k, v in IM.items():
    o[k] = Image.open(v).convert("RGB")
    print(f"ouvert {k:10s} {v.split('/')[-1]:32s} {o[k].size[0]}x{o[k].size[1]}")


def med(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(p[i] for p in pts)[len(pts) // 2] for i in range(3))


print("\n(a) bords de cartes : lignes dont la mediane x=[60,1020] est le bord (60,62,53)+-6")
for k, y0, y1 in [("REF149", 1000, 1740), ("CAP2400", 940, 1900),
                  ("CAP1920", 600, 1442), ("CAPBAS1920", 600, 1442)]:
    im = o[k]
    runs, deb = [], None
    for y in range(y0, y1):
        m = med(im, 60, y, 1020, y + 1)
        est = all(abs(m[i] - (60, 62, 53)[i]) <= 8 for i in range(3))
        if est and deb is None:
            deb = y
        elif not est and deb is not None:
            runs.append((deb, y - 1))
            deb = None
    if deb is not None:
        runs.append((deb, y1 - 1))
    print(f"  {k:10s} bords={runs}")
    h = [(runs[i + 1][1] - runs[i][0] + 1) for i in range(0, len(runs) - 1, 2)] if len(runs) >= 2 else []
    pas = [runs[i + 2][0] - runs[i][0] for i in range(0, len(runs) - 2, 2)]
    print(f"             hauteurs={h}  pas={pas}")

print("\n(b) extension X du filet, prise SUR le filet (ref y=1748)")
px = o["REF149"].load()
xs = [x for x in range(0, 1080) if abs(px[x, 1748][2] - 64) <= 8 and px[x, 1748][2] - px[x, 1748][0] > 10]
print(f"  REF149 y=1748 : x=[{min(xs)},{max(xs)}] ({max(xs)-min(xs)+1} px) couleur={px[540,1748]}")
print(f"  (liseré du téléphone exclu : x=0..2 = {px[1,1748]})")

print("\n(c) contraste de la frontiere du haut de bande (WCAG, sur les medianes)")
def lr(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return .2126 * f(c[0]) + .7152 * f(c[1]) + .0722 * f(c[2])
def ctr(a, b):
    x, y = lr(a), lr(b)
    return (max(x, y) + .05) / (min(x, y) + .05)
r_pan, r_fil, r_plq = med(o["REF149"], 6, 1735, 1074, 1744), med(o["REF149"], 6, 1746, 1074, 1751), med(o["REF149"], 6, 1755, 1074, 1770)
c_pan, c_plq = med(o["CAP2400"], 6, 1905, 1074, 1921), med(o["CAP2400"], 6, 1925, 1074, 1940)
print(f"  REF panneau={r_pan} filet={r_fil} plaque={r_plq}")
print(f"      contraste filet/panneau = {ctr(r_fil, r_pan):.2f}:1   plaque/panneau = {ctr(r_plq, r_pan):.2f}:1")
print(f"  CAP panneau={c_pan} plaque={c_plq}")
print(f"      contraste plaque/panneau = {ctr(c_plq, c_pan):.2f}:1  (aucun filet)")

print("\n(d) ascenseur : pixels clairs de la colonne x=[1055,1079] dans la zone de liste")
for k, y0, y1 in [("CAP2400", 940, 1900), ("CAP1920", 600, 1430), ("CAPBAS1920", 600, 1430)]:
    im = o[k]
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(1055, 1080)
           if sum(px[x, y]) / 3 > 55]
    if pts:
        print(f"  {k:10s} {len(pts)} px clairs ; x=[{min(p[0] for p in pts)},{max(p[0] for p in pts)}] "
              f"y=[{min(p[1] for p in pts)},{max(p[1] for p in pts)}] couleur={px[pts[len(pts)//2][0], pts[len(pts)//2][1]]}")
    else:
        print(f"  {k:10s} aucun pixel clair (pas d'ascenseur)")

print("\n(e) colonne de texte de la carte compteur : premier x d'encre")
def premier_x(im, y0, y1, seuil=90):
    px = im.load()
    xs = [x for x in range(40, 700) for y in range(y0, y1) if sum(px[x, y]) / 3 > seuil]
    return min(xs) if xs else None
print(f"  REF  chiffre (y 716-755) x={premier_x(o['REF149'], 716, 756)} ; "
      f"titre de carte (y 687-717) x={premier_x(o['REF149'], 687, 718)}")
print(f"  CAP  chiffre (y 810-851) x={premier_x(o['CAP2400'], 810, 852)} ; "
      f"titre de carte (y 799-829) x={premier_x(o['CAP2400'], 799, 830)}")
print("  (bord gauche de la carte : REF 50 / CAP 46)")
