#!/usr/bin/env python3
# Mesures ciblees : aire verte, encre entre carte et CTA, couleurs de texte par extremes,
# barre d'onglets, artefact du bandeau haut, recouvrement du surtitre par le jeton rouge.
import os
from PIL import Image

D = "/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/decision-du-jour/r2-2026-12-22"
def op(p):
    im = Image.open(os.path.join(D, p)).convert("RGB")
    print("OUVERT %-30s %s" % (os.path.basename(p), im.size)); return im
ref = op("reference-1080x2102.png")
c24 = op("captures/decision-1080x2400.png")
c19 = op("captures/decision-1080x1920.png")

def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata()); n = len(px)
    return tuple(sorted(p[i] for p in px)[n // 2] for i in range(3))
def lum(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])
def contrast(a, b):
    la, lb = lum(a), lum(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)
def extreme(im, box, dark=True):
    """couleur du coeur du glyphe : 2e percentile (ou 98e) de luminance dans la boite."""
    px = list(im.crop(box).getdata())
    px.sort(key=lum)
    k = max(0, int(0.02 * len(px))) if dark else min(len(px) - 1, int(0.98 * len(px)))
    return px[k]

print("\n=== A1b : aire verte (predicat large : G>R+15 et G>B+8) ===")
def gr(c): return c[1] > c[0] + 15 and c[1] > c[2] + 8 and c[1] > 40
for nom, im in (("ref", ref), ("jeu2400", c24), ("jeu1920", c19)):
    n = sum(1 for p in im.getdata() if gr(p))
    px = im.load(); top = None
    for y in range(im.height):
        if sum(1 for x in range(100, 980, 10) if gr(px[x, y])) > 60:
            top = y; break
    print("%-8s aire verte=%5.1f%%  1er rang majoritairement vert=%s (%s%% de la hauteur)"
          % (nom, 100.0 * n / (im.width * im.height), top,
             "%.1f" % (100.0 * top / im.height) if top else "-"))
print("feutrine jeu2400 (hors carte, x=40) :", med(c24, 25, 1380, 75, 1430))
print("fond    ref      (hors carte, x=40) :", med(ref, 25, 1080, 75, 1130))

print("\n=== A4b : profil d'encre entre le bas de la carte et le haut du CTA ===")
def ink_rows(im, y0, y1, seuil=150):
    px = im.load(); out = []
    for y in range(y0, y1):
        n = sum(1 for x in range(40, 1040, 2) if lum(px[x, y]) * 255 > seuil)
        if n > 20: out.append((y, n))
    return out
r = ink_rows(ref, 1500, 1800)
print("ref     rangs d'encre claire y=1500..1800 : %d rangs ; de y=%s a y=%s"
      % (len(r), r[0][0] if r else "-", r[-1][0] if r else "-"))
a = ink_rows(c24, 1860, 2040)
print("jeu2400 rangs d'encre claire y=1860..2040 : %d rangs ; de y=%s a y=%s"
      % (len(a), a[0][0] if a else "-", a[-1][0] if a else "-"))
b = ink_rows(c19, 1400, 1640)
print("jeu1920 rangs d'encre claire y=1400..1640 : %d rangs ; de y=%s a y=%s"
      % (len(b), b[0][0] if b else "-", b[-1][0] if b else "-"))
print("-> ref : deux blocs (legende italique PUIS 'LAISSER SUR LE ZINC'). jeu : un seul.")

print("\n=== A5b : CTA, couleurs reelles (extremes de luminance) ===")
print("ref     plaque=%s  titre=%s  contraste=%.2f:1"
      % (med(ref, 120, 1820, 220, 1850), extreme(ref, (180, 1880, 900, 1930)),
         contrast(med(ref, 120, 1820, 220, 1850), extreme(ref, (180, 1880, 900, 1930)))))
print("jeu2400 plaque=%s  titre=%s  contraste=%.2f:1"
      % (med(c24, 120, 2045, 220, 2075), extreme(c24, (140, 2085, 940, 2135)),
         contrast(med(c24, 120, 2045, 220, 2075), extreme(c24, (140, 2085, 940, 2135)))))

print("\n=== A3b : surtitre, couleur et contraste reels ===")
print("ref     encre=%s  fond=%s  contraste=%.2f:1"
      % (extreme(ref, (230, 858, 580, 886)), med(ref, 150, 858, 190, 886),
         contrast(extreme(ref, (230, 858, 580, 886)), med(ref, 150, 858, 190, 886))))
g = extreme(c24, (60, 1020, 620, 1060), dark=False)
f = med(c24, 40, 1090, 1040, 1100)
print("jeu2400 encre=%s  fond=%s  contraste=%.2f:1" % (g, f, contrast(g, f)))

print("\n=== A3c : le jeton rouge recouvre-t-il le surtitre ? ===")
def is_rouge(c): return c[0] > 120 and c[1] < 90 and c[2] < 80
px = c24.load()
cols = [x for x in range(600, 780) if any(is_rouge(px[x, y]) for y in range(1020, 1062))]
print("jeu2400 : colonnes rouges (jeton) dans la bande du surtitre y=1020..1062 : %d px, x=%s..%s"
      % (len(cols), min(cols) if cols else "-", max(cols) if cols else "-"))
pxr = ref.load()
colsr = [x for x in range(600, 780) if any(is_rouge(pxr[x, y]) for y in range(858, 918))]
print("ref     : colonnes rouges dans la bande du surtitre y=858..918 : %d px" % len(colsr))

print("\n=== A6b : barre d'onglets du bas ===")
def inkn(im, y0, y1, s=110):
    px = im.load()
    return sum(1 for y in range(y0, y1, 2) for x in range(40, 1040, 2) if lum(px[x, y]) * 255 > s)
print("jeu2400 encre y=2150..2390 (sous le CTA) = %d" % inkn(c24, 2150, 2390))
print("jeu1920 encre y=1700..1910 (sous le CTA) = %d" % inkn(c19, 1700, 1910))
print("ref     encre y=1960..2100 (sous le CTA) = %d" % inkn(ref, 1960, 2100))

print("\n=== B1 : artefact dans le bandeau haut, a gauche ===")
def inkbox(im, box, s=120):
    px = im.load(); X0, Y0, X1, Y1 = 10**9, 10**9, -1, -1
    for y in range(box[1], box[3]):
        for x in range(box[0], box[2]):
            if lum(px[x, y]) * 255 > s:
                X0 = min(X0, x); X1 = max(X1, x); Y0 = min(Y0, y); Y1 = max(Y1, y)
    return (X0, Y0, X1, Y1)
print("jeu2400 trait clair sous 'ARGENT', x=0..100 y=60..100 : bbox=%s" % (inkbox(c24, (0, 60, 100, 100)),))
print("ref     meme fenetre x=0..100 y=60..110 : bbox=%s (rien attendu a gauche du montant)"
      % (inkbox(ref, (0, 60, 100, 110)),))

print("\n=== C1 : papier de la carte, 3 fenetres plates ===")
for nom, im, ws in (("ref", ref, [(200, 1200, 320, 1240), (420, 1300, 540, 1340), (300, 950, 380, 980)]),
                    ("jeu2400", c24, [(200, 1250, 320, 1290), (420, 1330, 540, 1370), (300, 1200, 380, 1230)])):
    print(nom, [med(im, *w) for w in ws])
