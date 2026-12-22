#!/usr/bin/env python3
# 04 - la carte : structure de la carte de reference, hauteurs de capitale glyphe a glyphe,
#      et recherche d'encre la ou la maquette pose l'etiquette d'etat + le cout.
# Controle positif : la hauteur d'encre de « L'horizon » (meme texte, meme serif) REF vs JEU.
# Controle negatif : la largeur de la 1re carte, qui DOIT etre la meme (920 px) dans les deux.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def openim(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} taille={im.size[0]}x{im.size[1]}")
    return im

def lum(p): return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

def rle(im, x, y0, y1, tol=4):
    px = im.load(); out = []; cur = px[x, y0]; start = y0; acc = [cur]
    for y in range(y0+1, y1):
        p = px[x, y]
        if max(abs(p[i]-cur[i]) for i in range(3)) <= tol: acc.append(p)
        else:
            m = tuple(sorted(c[i] for c in acc)[len(acc)//2] for i in range(3))
            out.append((start, y-1, y-start, m)); start = y; cur = p; acc = [p]
    m = tuple(sorted(c[i] for c in acc)[len(acc)//2] for i in range(3))
    out.append((start, y1-1, y1-start, m)); return out

def capheight(im, x0, x1, y0, y1, seuil=30, nom=""):
    """extent d'encre vertical dans une fenetre etroite (un glyphe)"""
    px = im.load()
    vals = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1))
    bg = vals[len(vals)//2]
    ys = [y for y in range(y0, y1) if any(lum(px[x, y]) > bg+seuil for x in range(x0, x1))]
    xs = [x for x in range(x0, x1) if any(lum(px[x, y]) > bg+seuil for y in range(y0, y1))]
    if not ys:
        print(f"     {nom}: AUCUNE ENCRE dans x{x0}..{x1} y{y0}..{y1} (fond_lum={bg:.1f})")
        return None
    print(f"     {nom}: encre y {ys[0]}..{ys[-1]} h={ys[-1]-ys[0]+1}  x {xs[0]}..{xs[-1]} "
          f"larg={xs[-1]-xs[0]+1} (fond_lum={bg:.1f})")
    return ys[0], ys[-1]

REF = openim("reference-1080x2102.png")
print("  pile dans .elast, colonne x=90 (bord gauche des cartes) :")
for a, b, n, m in rle(REF, 90, 828, 1870):
    if n >= 3: print(f"     y {a:5d}..{b:5d} n={n:4d} rgb={m}")
print("  pile dans .elast, colonne x=540 (centre) :")
for a, b, n, m in rle(REF, 540, 828, 1870):
    if n >= 6: print(f"     y {a:5d}..{b:5d} n={n:4d} rgb={m}")
print()

J03 = openim("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
print("  pile dans .elast, colonne x=90 :")
for a, b, n, m in rle(J03, 90, 953, 1600):
    if n >= 3: print(f"     y {a:5d}..{b:5d} n={n:4d} rgb={m}")
print()
