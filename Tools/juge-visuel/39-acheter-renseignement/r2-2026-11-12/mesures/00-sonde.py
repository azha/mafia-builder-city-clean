#!/usr/bin/env python3
"""Sonde de calibration : couleurs et profils bruts. Imprime la taille de CHAQUE image ouverte."""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def op(p):
    im = Image.open(p).convert("RGB")
    print(f"  OUVERT {os.path.relpath(p, D)} -> {im.size}")
    return im

def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    n = len(px)
    return tuple(sorted(c[k] for c in px)[n // 2] for k in range(3))

print("== sonde E14a 1080x1920 (planche du haut) ==")
a = op(f"{D}/captures/E14a_Renseignement_1080x1920.png")
# colonne de droite : barre de defilement supposee
for x in range(1010, 1040):
    col = [a.getpixel((x, y)) for y in range(860, 1240, 10)]
    lum = [sum(c) / 3 for c in col]
    print(f"  x={x:4d} lum min={min(lum):6.1f} max={max(lum):6.1f} moy={sum(lum)/len(lum):6.1f}")

print()
print("== sonde E14c 1080x1920 (liste qui tient) ==")
c = op(f"{D}/captures/E14c_Renseignement_1080x1920.png")
for x in range(1010, 1040):
    col = [c.getpixel((x, y)) for y in range(860, 1240, 10)]
    lum = [sum(cc) / 3 for cc in col]
    print(f"  x={x:4d} lum min={min(lum):6.1f} max={max(lum):6.1f} moy={sum(lum)/len(lum):6.1f}")

print()
print("== couleurs temoins (controle positif : le meme or de bordure doit sortir pareil) ==")
r = op(f"{D}/reference/cadre-173.png")
print("  ref cadre-173  trait or sous le titre  (x 300..700, y 637..641) :", med(r, 300, 637, 700, 641))
print("  jeu E14a 1920  trait or sous le titre  (x 300..700, y 628..632) :", med(a, 300, 628, 700, 632))
print("  ref cadre-173  fond du panneau bas     (x 300..700, y 1700..1720):", med(r, 300, 1700, 700, 1720))
print("  jeu E14a 1920  fond du panneau bas     (x 300..700, y 1340..1360):", med(a, 300, 1340, 700, 1360))
