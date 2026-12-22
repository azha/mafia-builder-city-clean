#!/usr/bin/env python3
# 03 - lignes de texte : dans une zone, detecte les lignes d'encre (profil de lignes),
# donne pour chacune : y0..y1, hauteur, x0..x1, couleur de PIC d'encre (percentile 98 de luminance).
# Controle positif : la REF et la capture doivent donner la MEME hauteur d'encre pour
#   « L'horizon » (meme texte, meme famille DejaVu Serif, meme echelle x3,6).
# Controle negatif : « A PORTEE » (ref) vs « A PORTEE » (jeu) doit, lui, pouvoir differer.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def openim(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} taille={im.size[0]}x{im.size[1]}")
    return im

def lum(p):
    return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

def lignes(im, x0, x1, y0, y1, seuil=28, minrun=3):
    px = im.load()
    # fond = mediane des luminances de la zone
    vals = []
    for y in range(y0, y1, 2):
        for x in range(x0, x1, 2):
            vals.append(lum(px[x, y]))
    vals.sort()
    bg = vals[len(vals)//2]
    prof = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > bg + seuil)
        prof.append(n)
    out = []
    cur = None
    for i, n in enumerate(prof):
        y = y0 + i
        if n >= 2:
            if cur is None:
                cur = [y, y]
            else:
                cur[1] = y
        else:
            if cur is not None and cur[1]-cur[0]+1 >= minrun:
                out.append(tuple(cur))
            cur = None
    if cur is not None and cur[1]-cur[0]+1 >= minrun:
        out.append(tuple(cur))
    res = []
    for (a, b) in out:
        xs = [x for x in range(x0, x1) if any(lum(px[x, y]) > bg+seuil for y in range(a, b+1))]
        pix = [px[x, y] for y in range(a, b+1) for x in range(x0, x1) if lum(px[x, y]) > bg+seuil]
        pix.sort(key=lum)
        pic = pix[int(len(pix)*0.98)] if pix else (0, 0, 0)
        res.append(dict(y0=a, y1=b, h=b-a+1, x0=xs[0], x1=xs[-1], pic=pic, n=len(pix)))
    return bg, res

def show(titre, im, x0, x1, y0, y1, seuil=28):
    bg, r = lignes(im, x0, x1, y0, y1, seuil)
    print(f"  [{titre}] zone x{x0}..{x1} y{y0}..{y1} fond_lum={bg:.1f}")
    for d in r:
        print(f"     y {d['y0']:5d}..{d['y1']:5d} h={d['h']:3d}  x {d['x0']:4d}..{d['x1']:4d} "
              f"larg={d['x1']-d['x0']+1:4d}  pic={d['pic']} n={d['n']}")

REF = openim("reference-1080x2102.png")
show("REF enseigne (titre+sous-titre)", REF, 55, 1025, 487, 640)
show("REF fen 1 (02/5 + A PORTEE)", REF, 55, 355, 682, 790)
show("REF fen 2", REF, 390, 690, 682, 790)
show("REF carte 1 (Le second couteau)", REF, 80, 1000, 830, 1060)
show("REF cta6 + note6", REF, 55, 1025, 1905, 2070)
print()

J03 = openim("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
show("J03 enseigne", J03, 55, 1025, 557, 727)
show("J03 fen 1", J03, 55, 355, 770, 914)
show("J03 fen 2", J03, 390, 690, 770, 914)
show("J03 carte 1", J03, 80, 1000, 975, 1250)
show("J03 pann", J03, 55, 1025, 1639, 1884)
show("J03 cta + plus tard", J03, 55, 1025, 1923, 2160)
print()

J05 = openim("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
show("J05 enseigne", J05, 55, 1025, 557, 727)
show("J05 elast (rien + paliers)", J05, 55, 1025, 953, 1786)
show("J05 pann", J05, 55, 1025, 1825, 2101)
