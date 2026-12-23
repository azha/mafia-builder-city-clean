#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""07 — (a) QUEUE de la bulle : fill compare au fill de la BULLE (meme image, meme instrument)
       (b) bandeau sombre sous la file : les barres verticales d'ambiance, nettete et couleur
       (c) fond de la bulle : uniforme ou degrade
Toutes les couleurs : mediane d'une fenetre 7x7, centre a >= 3 px de tout bord.
Controle positif : la mediane du fond de bulle REF prise a deux endroits eloignes doit coincider
a <= 6/255 par canal (la maquette pose un aplat) -> si oui l'echantillonnage est sain.
Controle negatif : la meme paire sur la CAPTURE doit pouvoir differer (on ne force rien).
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))   # Tools/juge-visuel
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")
CAP = os.path.join(R, "passe-complete-2026-12-22",
                   "066-screen-5-exceptions-1080x2400.png")
ims = {}
for k, p in (("REF", REF), ("CAP", CAP)):
    im = Image.open(p).convert("RGB")
    ims[k] = im
    print("%s : %s taille=%s" % (k, os.path.basename(p), im.size))
print()


def med(im, cx, cy, n=7):
    px = im.load()
    v = [[], [], []]
    h = n // 2
    for dx in range(-h, h + 1):
        for dy in range(-h, h + 1):
            c = px[cx + dx, cy + dy]
            for i in range(3):
                v[i].append(c[i])
    return tuple(sorted(a)[len(a) // 2] for a in v)


print("=== CONTROLE POSITIF : aplat du fond de bulle REF, deux points eloignes ===")
a = med(ims["REF"], 700, 1230)
b = med(ims["REF"], 980, 1600)
print("  REF bulle (700,1230)=%s   (980,1600)=%s   delta par canal=%s"
      % (a, b, tuple(abs(a[i] - b[i]) for i in range(3))))
print("  -> echantillonnage sain si delta <= 6 par canal")
print()

print("=== (a) QUEUE vs BULLE ===")
# REF : queue vers x 268..292, y 1585 (pointe a x=260 selon script 06)
print("  REF fond de bulle  (x=350,y=1585) =", med(ims["REF"], 350, 1585))
print("  REF fond de queue  (x=278,y=1585) =", med(ims["REF"], 278, 1585))
print("  REF fond derriere  (x=272,y=1480) =", med(ims["REF"], 272, 1480), "(hors queue, fond ecran)")
# CAP : queue vers x 262..288, y 1950
print("  CAP fond de bulle  (x=350,y=1950) =", med(ims["CAP"], 350, 1950))
print("  CAP fond de queue  (x=272,y=1950) =", med(ims["CAP"], 272, 1950))
print("  CAP fond derriere  (x=272,y=1800) =", med(ims["CAP"], 272, 1800), "(hors queue, fond ecran)")
print()
print("  bbox de la queue : pixels distincts du fond d'ecran, dans la gouttiere buste<->bulle")


def bbox_pred(im, x0, y0, x1, y1, pred):
    px = im.load()
    mnx = mny = 10 ** 9
    mxx = mxy = -1
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                mnx = min(mnx, x); mxx = max(mxx, x)
                mny = min(mny, y); mxy = max(mxy, y)
    return None if mxx < 0 else (mnx, mny, mxx, mxy, mxx - mnx + 1, mxy - mny + 1)


def plus_clair_que(fond, seuil):
    def f(c):
        return sum(c) - sum(fond) > seuil
    return f


fond_ref = med(ims["REF"], 272, 1480)
fond_cap = med(ims["CAP"], 272, 1800)
print("  REF queue bbox :", bbox_pred(ims["REF"], 256, 1500, 292, 1660, plus_clair_que(fond_ref, 18)))
print("  CAP queue bbox :", bbox_pred(ims["CAP"], 254, 1850, 292, 2000, plus_clair_que(fond_cap, 18)))
print()

print("=== (c) fond de la bulle : profil vertical au centre (x=700) ===")
for k, (y0, y1) in (("REF", (1200, 1645)), ("CAP", (1580, 1985))):
    px = ims[k].load()
    print("  %s :" % k, " ".join("y%d=%s" % (y, px[700, y])
                                for y in range(y0, y1, (y1 - y0) // 8)))
print()

print("=== (b) BANDEAU sombre : barres verticales d'ambiance ===")
print("  profil horizontal, une ligne au milieu du bandeau")
for k, y in (("REF", 860), ("CAP", 1330)):
    px = ims[k].load()
    out = []
    for x in range(380, 980, 5):
        out.append((x, px[x, y]))
    print("  --- %s y=%d ---" % (k, y))
    for x, c in out:
        print("     x=%4d %s" % (x, c))
