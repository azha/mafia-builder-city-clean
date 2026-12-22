#!/usr/bin/env python3
# Correctifs : fenetres non tronquees pour la carte, CTA mesure DANS la plaque,
# artefact du HUD a GAUCHE du montant, papier echantillonne au MEME % de hauteur de carte,
# barre d'onglets (le chiffre 628 vient d'ici et non de m2).
import os
from PIL import Image
D = "/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/decision-du-jour/r2-2026-12-22"
def op(p):
    im = Image.open(os.path.join(D, p)).convert("RGB")
    print("OUVERT %-30s %s" % (os.path.basename(p), im.size)); return im
ref = op("reference-1080x2102.png"); c24 = op("captures/decision-1080x2400.png"); c19 = op("captures/decision-1080x1920.png")
def med(im, b):
    px = list(im.crop(b).getdata()); n = len(px)
    return tuple(sorted(p[i] for p in px)[n // 2] for i in range(3))
def lum(c):
    f = lambda v: (v / 255.0 / 12.92 if v / 255.0 <= 0.03928 else (((v / 255.0) + 0.055) / 1.055) ** 2.4)
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])
def contrast(a, b):
    la, lb = lum(a), lum(b); return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)
def extreme(im, b, dark=True):
    px = list(im.crop(b).getdata()); px.sort(key=lum)
    k = int(0.02 * len(px)) if dark else int(0.98 * len(px))
    return px[max(0, min(len(px) - 1, k))]
def is_pap(c): return c[0] > 205 and c[1] > 190 and 130 < c[2] < 215 and c[0] - c[2] > 25
def bb(im, pred, x0, y0, x1, y1, minrun=30):
    px = im.load(); X0 = Y0 = 10 ** 9; X1 = Y1 = -1
    for y in range(y0, y1, 2):
        run = 0
        for x in range(x0, x1, 2):
            if pred(px[x, y]):
                run += 1
                if run >= minrun:
                    X0 = min(X0, x - 2 * minrun); X1 = max(X1, x); Y0 = min(Y0, y); Y1 = max(Y1, y)
            else: run = 0
    return (X0, Y0, X1, Y1)

print("\n=== C1 : carte, fenetres ELARGIES (anti-troncature) ===")
for nom, im, y0, y1 in (("ref", ref, 620, 1600), ("jeu2400", c24, 1000, 1960), ("jeu1920", c19, 540, 1500)):
    b = bb(im, is_pap, 50, y0, 800, y1)
    w, h = b[2] - b[0], b[3] - b[1]
    marge = "TRONQUE" if (b[1] <= y0 + 2 or b[3] >= y1 - 2) else "ok"
    print("%-8s fenetre y=%d..%d [%s] bbox=%s L=%d (%.1f%%) H=%d (%.1f%%) H/L=%.3f"
          % (nom, y0, y1, marge, b, w, 100.0 * w / im.width, h, 100.0 * h / im.height, h / float(w)))

print("\n=== C2 : 1920 = 2400 decale ? (temoin de l'ecart #9) ===")
px24, px19 = c24.load(), c19.load()
ident = sum(1 for y in range(600, 1900, 7) for x in range(0, 1080, 7) if px19[x, y] == px24[x, y + 480])
tot = len(range(600, 1900, 7)) * len(range(0, 1080, 7))
print("pixels identiques entre jeu1920(x,y) et jeu2400(x,y+480) : %d / %d = %.1f%%" % (ident, tot, 100.0 * ident / tot))

print("\n=== C3 : CTA, mesures DANS la plaque ===")
# bornes verticales de la plaque de laiton (jaune sature), colonne x=540
def is_laiton(c): return c[0] > 120 and c[1] > 90 and c[2] < 110 and c[0] - c[2] > 60
ys = [y for y in range(1950, 2200) if is_laiton(px24[120, y])]
print("jeu2400 plaque laiton colonne x=120 : y=%s..%s (H=%s)" % (ys[0] if ys else "-", ys[-1] if ys else "-", len(ys)))
print("jeu2400 fond plaque      =", med(c24, (110, ys[0] + 20, 200, ys[0] + 45)) if ys else "-")
print("jeu2400 titre (y=2005..2045)    encre=%s  contraste=%.2f:1"
      % (extreme(c24, (150, 2005, 930, 2045)), contrast(extreme(c24, (150, 2005, 930, 2045)), med(c24, (110, 1995, 140, 2050)))))
print("jeu2400 sous-ligne (y=2060..2095) encre=%s  contraste=%.2f:1"
      % (extreme(c24, (110, 2060, 970, 2095)), contrast(extreme(c24, (110, 2060, 970, 2095)), med(c24, (60, 2060, 85, 2095)))))
print("ref     titre  encre=%s fond=%s contraste=%.2f:1"
      % (extreme(ref, (180, 1880, 900, 1930)), med(ref, (120, 1820, 220, 1850)),
         contrast(extreme(ref, (180, 1880, 900, 1930)), med(ref, (120, 1820, 220, 1850)))))
print("ref     sous-ligne encre=%s contraste=%.2f:1"
      % (extreme(ref, (130, 1950, 950, 1990)), contrast(extreme(ref, (130, 1950, 950, 1990)), med(ref, (120, 1820, 220, 1850)))))

print("\n=== C4 : artefact du HUD, A GAUCHE du montant (x<45) ===")
def inkbox(im, b, s):
    px = im.load(); X0 = Y0 = 10 ** 9; X1 = Y1 = -1; n = 0
    for y in range(b[1], b[3]):
        for x in range(b[0], b[2]):
            if lum(px[x, y]) * 255 > s:
                n += 1; X0 = min(X0, x); X1 = max(X1, x); Y0 = min(Y0, y); Y1 = max(Y1, y)
    return (X0, Y0, X1, Y1), n
print("jeu2400 x=0..45  y=55..110 seuil 12 :", inkbox(c24, (0, 55, 45, 110), 12))
print("ref     x=0..45  y=60..120 seuil 12 :", inkbox(ref, (0, 60, 45, 120), 12))
print("jeu2400 x=0..100 y=55..110 seuil 12 :", inkbox(c24, (0, 55, 100, 110), 12))

print("\n=== C5 : papier au MEME %% de hauteur de carte ===")
# ref carte y 720..1486 (H=766) ; jeu2400 carte y 1104..1848 (H=744)
for frac in (0.22, 0.45, 0.68):
    yr = int(720 + 766 * frac); yj = int(1104 + 744 * frac)
    print("a %2d%% de la hauteur de carte : ref y=%d -> %s   jeu y=%d -> %s"
          % (frac * 100, yr, med(ref, (250, yr, 330, yr + 24)), yj, med(c24, (250, yj, 330, yj + 24))))

print("\n=== C6 : barre d'onglets (source du chiffre 628) ===")
for nom, im, y0, y1 in (("jeu2400", c24, 2150, 2395), ("jeu1920", c19, 1700, 1915), ("ref(bas)", ref, 1960, 2100)):
    px = im.load(); n = sum(1 for y in range(y0, y1, 2) for x in range(40, 1040, 2) if lum(px[x, y]) * 255 > 35)
    print("%-9s encre (seuil 35) y=%d..%d = %d" % (nom, y0, y1, n))
