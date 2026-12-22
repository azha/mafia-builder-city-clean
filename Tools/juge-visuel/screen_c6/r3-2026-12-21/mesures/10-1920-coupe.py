#!/usr/bin/env python3
# 10 - 1080x1920 : qu'est-ce qui est coupe, et de combien ? (fenetre de liste vs son contenu)
# Controle positif : a 1080x2400 la meme ligne n'est PAS coupee -> son encre y est entiere.
# Controle negatif : la fenetre de liste, dont les bornes DOIVENT differer entre 1920 et 2400.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} {im.size[0]}x{im.size[1]}")
    return im
def lum(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def lignes(im, x0, x1, y0, y1, seuil=28, minrun=3, nom=""):
    px = im.load()
    v = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1, 2))
    bg = v[len(v)//2]
    out = []; cur = None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > bg+seuil)
        if n >= 2: cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur and cur[1]-cur[0]+1 >= minrun: out.append(tuple(cur))
            cur = None
    if cur and cur[1]-cur[0]+1 >= minrun: out.append(tuple(cur))
    print(f"  [{nom}] y{y0}..{y1} fond={bg:.1f} : " +
          ", ".join(f"{a}..{b}(h={b-a+1})" for a, b in out))
    return out

print("J03 — fenetre de liste 850..1158 (bordures #2a3648 mesurees en 09)")
a = op("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")
lignes(a, 115, 1000, 853, 1156, nom="J03 1920 haut de liste : lignes de la carte")
b = op("captures/J03_HorizonPiedBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")
lignes(b, 115, 1000, 853, 1156, nom="J03 1920 BAS de liste : lignes de la carte")
print()
print("J05 — fenetre de liste 850..1624")
c = op("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")
lignes(c, 115, 1000, 853, 1621, nom="J05 1920 haut de liste")
d = op("captures/J05_HorizonVideBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")
lignes(d, 115, 1000, 853, 1621, nom="J05 1920 BAS de liste")
print()
print("temoin a 2400 (non coupe) :")
e = op("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
lignes(e, 115, 1000, 956, 1786, nom="J05 2400")
print()
print("ascenseur : colonne de pixels clairs pres du bord droit de la fenetre de liste")
for nom, im, y0, y1 in (("J03_1920", a, 853, 1156), ("J03_1920B", b, 853, 1156),
                        ("J05_1920", c, 853, 1621), ("J05_1920B", d, 853, 1621)):
    px = im.load()
    best = None
    for x in range(995, 1035):
        n = sum(1 for y in range(y0, y1) if lum(px[x, y]) > 45)
        if best is None or n > best[1]: best = (x, n)
    xs = [x for x in range(995, 1035)
          if sum(1 for y in range(y0, y1) if lum(px[x, y]) > 45) > 20]
    ys = [y for y in range(y0, y1) if best and lum(px[best[0], y]) > 45]
    print(f"   {nom}: colonnes claires x={xs} ; sur x={best[0]} encre y {ys[0] if ys else '-'}"
          f"..{ys[-1] if ys else '-'} (n={best[1]})")
