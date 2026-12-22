#!/usr/bin/env python3
# 08 - chrome (bandeau + dock) contre le CANON du HUD, jamais contre la barre de la reference.
# Echelle : canon 1176 px = 392 CSS (x3) ; capture 1080 px = 392 CSS (x2,755) => canon x0,9184.
# Controle positif : le filet dore sous le bandeau, y=153..155 au canon -> 141 attendu en jeu.
# Controle negatif : le dock, ancre EN BAS, donc compare en distance au bas de l'image.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
K = 1080/1176
def op(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} {im.size[0]}x{im.size[1]}")
    return im
def lum(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def encre(im, x0, x1, y0, y1, seuil=30, nom=""):
    px = im.load()
    v = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1))
    bg = v[len(v)//2]
    ys = [y for y in range(y0, y1) if any(lum(px[x, y]) > bg+seuil for x in range(x0, x1))]
    xs = [x for x in range(x0, x1) if any(lum(px[x, y]) > bg+seuil for y in range(y0, y1))]
    if not ys:
        print(f"   {nom}: AUCUNE ENCRE (fond={bg:.1f})"); return None
    pix = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)
                  if lum(px[x, y]) > bg+seuil), key=lum)
    print(f"   {nom}: y {ys[0]}..{ys[-1]} h={ys[-1]-ys[0]+1}  x {xs[0]}..{xs[-1]} l={xs[-1]-xs[0]+1}"
          f"  pic={pix[-max(1,len(pix)//50)]} fond={bg:.1f}")
    return xs[0], xs[-1], ys[0], ys[-1]

HUD = op("hud-canon-1176.png")
J03 = op("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
hw, hh = HUD.size
jw, jh = J03.size

print("A. bandeau — canon (px canon) puis jeu (px jeu) et jeu attendu = canon x0,9184")
encre(HUD, 40, 300, 20, 70, nom="canon ARGENT (libelle)")
encre(J03, 30, 300, 15, 60, nom="jeu   ARGENT (libelle)")
encre(HUD, 40, 300, 70, 125, nom="canon valeur argent")
encre(J03, 30, 300, 60, 115, nom="jeu   valeur argent")
encre(HUD, 40, 300, 120, 145, nom="canon barre d'argent (sous la valeur)")
encre(J03, 30, 300, 100, 135, nom="jeu   meme zone")
encre(HUD, 830, 1140, 20, 130, nom="canon aile droite")
encre(J03, 760, 1050, 15, 120, nom="jeu   aile droite")
print()

print("B. jauge ronde : extremes dores sur une ligne horizontale au centre du cercle")
for lab, im, y in (("canon", HUD, 120), ("jeu", J03, 110)):
    px = im.load(); w = im.size[0]
    xs = [x for x in range(w) if px[x, y][0] > 120 and px[x, y][0]-px[x, y][2] > 40]
    print(f"   {lab} y={y} : anneau dore x {xs[0]}..{xs[-1]}  diametre={xs[-1]-xs[0]+1}"
          f"  centre={(xs[0]+xs[-1])/2:.1f}")
print("   jeu : losange dore sous la jauge ?")
encre(J03, 500, 580, 200, 250, nom="jeu   zone sous la jauge")
encre(HUD, 545, 632, 218, 272, nom="canon meme zone (x/0,9184)")
print()

print("C. dock — distance au BAS de l'image")
r = encre(HUD, 100, 1100, hh-130, hh-60, nom="canon libelles du dock")
if r: print(f"      canon : bas-{hh-r[3]} px  => attendu en jeu bas-{(hh-r[3])*K:.0f} px")
r = encre(J03, 100, 1050, jh-130, jh-40, nom="jeu   libelles du dock")
if r: print(f"      jeu   : bas-{jh-r[3]} px")
print("   medaillons : encre a l'interieur du 1er cercle (icone)")
encre(HUD, 225, 335, 1865, 1975, nom="canon icone 1 (interieur du cercle)")
encre(J03, 205, 310, 2175, 2280, nom="jeu   icone 1 (interieur du cercle)")
encre(HUD, 430, 540, 1865, 1975, nom="canon icone 2")
encre(J03, 395, 500, 2175, 2280, nom="jeu   icone 2")
