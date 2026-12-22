#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""09 — CTA (le 1er objet de l'ordre de lecture), cartouche d'archives, pastilles, ▼.
Controle positif : la LARGEUR du CTA (meme gouttiere laterale dans les deux maquettes)
doit coincider a <= 1,5 % -> si oui l'echelle horizontale 1:1 est verifiee sur un objet reel.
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


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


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


print("=== CTA : coupe horizontale au milieu du pave, puis coupe verticale ===")
for k, y in (("REF", 1790), ("CAP", 2130)):
    px = ims[k].load()
    seq = []
    x = 10
    while x < 1070:
        seq.append((x, px[x, y]))
        x += 1
    # transitions
    print("  --- %s y=%d : premieres/dernieres transitions ---" % (k, y))
    prev = None
    trans = []
    for x, c in seq:
        l = lum(c)
        band = 0 if l < 40 else (1 if l < 120 else 2)
        if prev is not None and band != prev:
            trans.append((x, band, c))
        prev = band
    for t in trans[:8]:
        print("     x=%4d -> bande %d  %s" % t)
    print("     ... %d transitions au total ; dernieres :" % len(trans))
    for t in trans[-8:]:
        print("     x=%4d -> bande %d  %s" % t)
print()

print("=== CTA : coupe verticale au centre (x=540) ===")
for k, (y0, y1) in (("REF", (1670, 1905)), ("CAP", (2035, 2225))):
    px = ims[k].load()
    print("  --- %s ---" % k)
    prev = None
    for y in range(y0, y1):
        l = lum(px[540, y])
        band = 0 if l < 40 else (1 if l < 120 else 2)
        if prev is not None and band != prev:
            print("     y=%4d -> bande %d  %s" % (y, band, px[540, y]))
        prev = band
print()

print("=== CTA : hauteur de capitale du libelle et de la sous-ligne (encre sombre sur creme) ===")


def encre_sombre(im, x0, y0, x1, y1, seuil=120):
    px = im.load()
    ys = [y for y in range(y0, y1) if any(lum(px[x, y]) < seuil for x in range(x0, x1))]
    if not ys:
        return None
    # segments
    segs = []
    d = ys[0]
    for i in range(1, len(ys)):
        if ys[i] != ys[i - 1] + 1:
            segs.append((d, ys[i - 1], ys[i - 1] - d + 1))
            d = ys[i]
    segs.append((d, ys[-1], ys[-1] - d + 1))
    return segs


print("  REF (x 120..960, y 1720..1870) :", encre_sombre(ims["REF"], 120, 1720, 960, 1870))
print("  CAP (x 120..960, y 2070..2200) :", encre_sombre(ims["CAP"], 120, 2070, 960, 2200))
print()

print("=== Couleurs du CTA ===")
print("  REF remplissage creme (540,1750) =", med(ims["REF"], 540, 1750))
print("  CAP remplissage creme (540,2080) =", med(ims["CAP"], 540, 2080))
print("  REF encre du libelle (mediane des px sombres) / CAP : voir coupe")
print()

print("=== Cartouche 'Escalades archivees' : bordure ===")
for k, (x, y0, y1) in (("REF", (540, 1930, 1960)), ("CAP", (540, 2230, 2270))):
    px = ims[k].load()
    print("  %s x=%d :" % (k, x), " ".join("y%d=%s" % (y, px[x, y]) for y in range(y0, y1, 3)))
for k, (x, y0, y1) in (("REF", (540, 2040, 2075)), ("CAP", (540, 2350, 2385))):
    px = ims[k].load()
    print("  %s bas x=%d :" % (k, x), " ".join("y%d=%s" % (y, px[x, y]) for y in range(y0, y1, 3)))
print()

print("=== Pastilles (pilules bordees) dans la bulle ===")


def bbox(im, x0, y0, x1, y1, pred):
    px = im.load()
    mnx = mny = 10 ** 9
    mxx = mxy = -1
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                mnx = min(mnx, x); mxx = max(mxx, x)
                mny = min(mny, y); mxy = max(mxy, y)
    return None if mxx < 0 else (mnx, mny, mxx, mxy, mxx - mnx + 1, mxy - mny + 1)


def clair(c):
    return lum(c) > 90


print("  REF pastilles (y 1360..1420) :", bbox(ims["REF"], 320, 1360, 1050, 1420, clair))
print("  CAP pastilles (y 1700..1760) :", bbox(ims["CAP"], 320, 1700, 1050, 1760, clair))
print()

print("=== ▼ et haut du medaillon : y du bas du ▼ et y du haut du lisere ===")
for k, (x, y0, y1) in (("REF", (207, 750, 800)), ("CAP", (204, 1095, 1145))):
    px = ims[k].load()
    print("  %s x=%d :" % (k, x), " ".join("y%d=%s" % (y, px[x, y]) for y in range(y0, y1, 2)))
