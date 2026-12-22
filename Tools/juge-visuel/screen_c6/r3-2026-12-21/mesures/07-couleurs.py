#!/usr/bin/env python3
# 07 - couleurs et effets : liseré doré (4 cotes), lueur cyan des compteurs, puce des conditions,
#      ombre interne du cadre de liste, fond (degrades radiaux).
# Controle positif : le liseré du HAUT, qui doit rendre #b08d3e (176,141,62) des deux cotes.
# Controle negatif : le meme liseré en BAS, interroge de la meme facon.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} {im.size[0]}x{im.size[1]}")
    return im
def med(im, x0, x1, y0, y1):
    px = im.load()
    v = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(c[i] for c in v)[len(v)//2] for i in range(3))
def maxlum(im, x0, x1, y0, y1):
    px = im.load()
    v = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    v.sort(key=lambda p: 0.2126*p[0]+0.7152*p[1]+0.0722*p[2])
    return v[-1]

REF = op("reference-1080x2102.png")
J03 = op("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")

print("A. liseré doré du cadre (.cerne) — mediane sur 3 px d'epaisseur")
print("   REF  haut  y452..455 x300..800 :", med(REF, 300, 800, 452, 455))
print("   REF  bas   y2076..2079 x300..800:", med(REF, 300, 800, 2076, 2079))
print("   REF  gauche x21..24 y900..1500  :", med(REF, 21, 24, 900, 1500))
print("   REF  droite x1056..1059 y900..1500:", med(REF, 1056, 1059, 900, 1500))
print("   JEU  haut  y522..525 x300..800  :", med(J03, 300, 800, 522, 525))
print("   JEU  bas   y2378..2382 x300..800:", med(J03, 300, 800, 2378, 2382))
print("   JEU  gauche x18..24 y900..1500  :", maxlum(J03, 18, 25, 900, 1500), "(pic)")
print("   JEU  droite x1055..1062 y900..1500:", maxlum(J03, 1055, 1062, 900, 1500), "(pic)")
print("   JEU  bas (pic sur 8 px) x300..800 y2374..2386 :", maxlum(J03, 300, 800, 2374, 2386))
print()

print("B. lueur cyan interne des compteurs (.fen box-shadow inset #7fd4d91f)")
print("   profil horizontal au milieu du compteur 1, de son bord gauche vers le centre")
for lab, im, y, x0 in (("REF", REF, 786, 679), ("JEU", J03, 908, 767)):
    px = im.load()
    # y = 4 px au-dessus du bord bas du compteur ; x0 = bord gauche du compteur
    xs = [x0+2, x0+6, x0+12, x0+20, x0+40, x0+80, x0+150]
    print(f"   {lab} y={y} :", [(x, px[x, y]) for x in xs])
print("   REF  centre du compteur 1 (loin des bords) :", med(REF, 180, 240, 745, 752))
print("   JEU  centre du compteur 1 (loin des bords) :", med(J03, 180, 240, 893, 900))
print()

print("C. puce « · » des conditions")
print("   REF  x126..136 y972..994 pic :", maxlum(REF, 124, 138, 968, 998))
print("   JEU  x122..136 y1175..1209 pic:", maxlum(J03, 120, 140, 1172, 1212))
print()

print("D. fond du cadre de liste (.elast #0d0f10) — bord puis centre")
print("   REF  bord gauche x56..70 y1000..1200 :", med(REF, 56, 70, 1000, 1200))
print("   REF  entre deux cartes x400..700 y1066..1076 :", med(REF, 400, 700, 1066, 1076))
print("   JEU  bord gauche x56..70 y1300..1500 :", med(J03, 56, 70, 1300, 1500))
print("   JEU  centre du vide x400..700 y1350..1550 :", med(J03, 400, 700, 1350, 1550))
print()

print("E. fond du panneau (.hrz6 : radial dore en haut, cyan en bas) — marge gauche x30..44")
for lab, im, ys in (("REF", REF, [470, 560, 660, 800, 1100, 1500, 1800, 1950, 2050]),
                    ("JEU", J03, [540, 630, 740, 880, 1200, 1700, 2000, 2150, 2330])):
    px = im.load()
    print(f"   {lab} :", [(y, med(im, 30, 44, y, y+6)) for y in ys])
