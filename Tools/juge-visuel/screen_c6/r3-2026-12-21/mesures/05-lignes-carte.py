#!/usr/bin/env python3
# 05 - lignes DANS la carte (fond #111823) + zone de l'etiquette d'etat / du cout.
# Controle positif : la carte de la REF et celle du JEU ont le meme fond (17,24,35)/(13,22,34),
#   donc le meme seuil d'encre convient aux deux.
# Controle negatif : la zone droite de la carte REF (etiquette NEUF + « 3 jetons ») DOIT rendre
#   de l'encre ; la meme zone en jeu est interrogee avec le meme seuil.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def openim(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} taille={im.size[0]}x{im.size[1]}")
    return im
def lum(p): return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

def lignes(im, x0, x1, y0, y1, seuil=28, minrun=3, nom=""):
    px = im.load()
    vals = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1, 2))
    bg = vals[len(vals)//2]
    out = []; cur = None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > bg+seuil)
        if n >= 2:
            cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur and cur[1]-cur[0]+1 >= minrun: out.append(tuple(cur))
            cur = None
    if cur and cur[1]-cur[0]+1 >= minrun: out.append(tuple(cur))
    print(f"  [{nom}] x{x0}..{x1} y{y0}..{y1} fond_lum={bg:.1f} -> {len(out)} ligne(s)")
    for (a, b) in out:
        xs = [x for x in range(x0, x1) if any(lum(px[x, y]) > bg+seuil for y in range(a, b+1))]
        pix = sorted((px[x, y] for y in range(a, b+1) for x in range(x0, x1)
                      if lum(px[x, y]) > bg+seuil), key=lum)
        pic = pix[int(len(pix)*0.98)]
        print(f"     y {a:5d}..{b:5d} h={b-a+1:3d}  x {xs[0]:4d}..{xs[-1]:4d} larg={xs[-1]-xs[0]+1:4d}"
              f"  pic={pic} n={len(pix)}")
    return out

def glyphe(im, x0, x1, y0, y1, nom, seuil=30):
    px = im.load()
    vals = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1))
    bg = vals[len(vals)//2]
    ys = [y for y in range(y0, y1) if any(lum(px[x, y]) > bg+seuil for x in range(x0, x1))]
    if not ys:
        print(f"     {nom}: AUCUNE ENCRE (fond_lum={bg:.1f})"); return
    print(f"     {nom}: y {ys[0]}..{ys[-1]}  hauteur={ys[-1]-ys[0]+1} px (fond_lum={bg:.1f})")

REF = openim("reference-1080x2102.png")
lignes(REF, 115, 1000, 858, 1059, nom="REF carte 1 entiere")
lignes(REF, 115, 790,  858, 1059, nom="REF carte 1 colonne gauche")
lignes(REF, 800, 1000, 858, 1059, nom="REF carte 1 colonne droite (etiq + cout)")
print("  glyphes REF :")
glyphe(REF, 332, 360, 500, 570, "L de « L'horizon » (titre d'ecran)")
glyphe(REF, 117, 145, 870, 925, "L de « Le second couteau » (titre de carte)")
glyphe(REF, 148, 700, 965, 1000, "ligne de condition 1 (encre complete)")
print()

J03 = openim("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
lignes(J03, 115, 1000, 983, 1243, nom="J03 carte 1 entiere")
lignes(J03, 800, 1000, 983, 1243, nom="J03 carte 1 colonne droite (meme zone)")
print("  glyphes J03 :")
glyphe(J03, 331, 362, 590, 660, "L de « L'horizon » (titre d'ecran)")
glyphe(J03, 123, 160, 1015, 1075, "D de « Des consignes plus longues » (titre de carte)")
glyphe(J03, 155, 790, 1170, 1215, "ligne de condition (encre complete)")
print()

J05 = openim("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
lignes(J05, 60, 1020, 953, 1786, nom="J05 elast entier", minrun=3)
