#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""06 — Reprise propre de trois mesures contaminees au script 05, + textes.
  (a) lisere d'or du medaillon 1 : fenetre coupee AVANT le rail (REF) pour ne pas compter le rail
  (c) marqueur ▼ : fenetre coupee AVANT le haut du lisere du medaillon
  (b) queue de la bulle : balayage demarre APRES le bord droit du buste detache
  (e) ligne du soir, nom sous le medaillon, legende : bbox de l'encre claire
Controle positif : REF marqueur ▼ doit retomber sur x 196..219 (deja isole proprement au script 05,
fenetre non contaminee cote REF) ; si oui, la methode (c) est fiable.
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


def orlis(c):
    r, g, b = c
    return r > 150 and (r - b) >= 90


def navy(c):
    r, g, b = c
    return (b - r) >= 12 and b >= 35


def creme(c):
    r, g, b = c
    return r > 150 and g > 140 and b > 110


def bbox(im, x0, y0, x1, y1, pred):
    px = im.load()
    mnx = mny = 10 ** 9
    mxx = mxy = -1
    n = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                n += 1
                mnx = min(mnx, x); mxx = max(mxx, x)
                mny = min(mny, y); mxy = max(mxy, y)
    return None if mxx < 0 else (mnx, mny, mxx, mxy, mxx - mnx + 1, mxy - mny + 1, n)


def dire(nom, b):
    if b is None:
        print("  %-38s : AUCUN pixel" % nom)
    else:
        print("  %-38s : x %d..%d (l=%d) y %d..%d (h=%d) centre_x=%.1f n=%d"
              % (nom, b[0], b[2], b[4], b[1], b[3], b[5], (b[0] + b[2]) / 2.0, b[6]))


print("=== (a) lisere d'or du medaillon 1, fenetre SANS le rail ===")
dire("REF medaillon 1 (y 770..920)", bbox(ims["REF"], 80, 770, 380, 920, orlis))
dire("CAP medaillon 1 (y 1115..1400)", bbox(ims["CAP"], 80, 1115, 380, 1400, orlis))
print("  note REF : fenetre arretee a y=920 (rail a partir de 923) -> hauteur tronquee ;")
print("  la hauteur du medaillon REF est celle du navy, 203 px (script 04, carre 203x203).")
print()

print("=== (c) marqueur ▼, fenetre AU-DESSUS du lisere ===")
dire("REF ▼ (y 740..778)", bbox(ims["REF"], 120, 740, 330, 778, orlis))
dire("CAP ▼ (y 1080..1118)", bbox(ims["CAP"], 120, 1080, 330, 1118, orlis))
print()

print("=== (b) queue de la bulle : balayage a partir de x=258 (buste exclu) ===")
for k, (y0, y1) in (("REF", (1180, 1660)), ("CAP", (1560, 1995))):
    px = ims[k].load()
    res = []
    for y in range(y0, y1, 3):
        xm = None
        for x in range(258, 340):
            if navy(px[x, y]):
                xm = x
                break
        res.append((y, xm))
    corps = max(v for _, v in res if v is not None)
    saillies = [(y, corps - v) for y, v in res if v is not None and corps - v > 4]
    print("  %s : bord gauche du CORPS = x %d ; lignes en saillie > 4 px : %d"
          % (k, corps, len(saillies)))
    if saillies:
        print("        saillie max = %d px, de y=%d a y=%d"
              % (max(s for _, s in saillies), saillies[0][0], saillies[-1][0]))
        for y, s in saillies:
            print("        y=%4d saillie=%2d px" % (y, s))
    else:
        print("        AUCUNE saillie : pas de queue detectee")
print()

print("=== (e) ligne du soir (texte creme sur la photo) ===")
dire("REF ligne du soir (y 640..720)", bbox(ims["REF"], 20, 640, 1060, 720, creme))
dire("CAP ligne du soir (y 1010..1095)", bbox(ims["CAP"], 20, 1010, 1060, 1095, creme))
print()

print("=== (e2) nom + legende sous le medaillon 1 ===")
dire("REF nom 'Lt. Kane' (y 1036..1080)", bbox(ims["REF"], 20, 1036, 400, 1080, creme))
dire("REF legende (y 1088..1150)", bbox(ims["REF"], 20, 1088, 400, 1150, creme))
dire("CAP nom + legende (y 1390..1450)", bbox(ims["CAP"], 20, 1390, 400, 1450, creme))
print()

print("=== (f) CTA creme et rangee d'archives ===")
dire("REF CTA (y 1660..1910)", bbox(ims["REF"], 10, 1660, 1070, 1910, creme))
dire("CAP CTA (y 2030..2230)", bbox(ims["CAP"], 10, 2030, 1070, 2230, creme))
print()

print("=== (g) PHOTO du decor : luminance moyenne d'une bande sans texte ===")


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


def moy_zone(im, x0, y0, x1, y1):
    px = im.load()
    s = 0.0
    n = 0
    mx = 0.0
    for y in range(y0, y1, 3):
        for x in range(x0, x1, 3):
            l = lum(px[x, y])
            s += l
            n += 1
            mx = max(mx, l)
    return s / n, mx


# bande de facade, juste AU-DESSUS de la ligne du soir, sans texte, sur toute la largeur
print("  REF facade y 440..640 : moy=%.2f max=%.2f" % moy_zone(ims["REF"], 10, 440, 1070, 640))
print("  CAP facade y 600..1000 : moy=%.2f max=%.2f" % moy_zone(ims["CAP"], 10, 600, 1070, 1000))
print("  REF haut (y 230..430, hors chrome, hors photo) : moy=%.2f max=%.2f"
      % moy_zone(ims["REF"], 10, 230, 1070, 430))
print("  CAP haut (y 10..460) : moy=%.2f max=%.2f" % moy_zone(ims["CAP"], 10, 10, 1070, 460))
