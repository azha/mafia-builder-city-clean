#!/usr/bin/env python3
# m12 — CE QUE LA LIGNE MONTRE APRES L'ACHAT : le mot « ON LE REGARDE » (E14b / cadre-174, rangee 1),
#        a la place du bouton ; et les etiquettes d'etat « IL TIENT / IL A PEUR / INJOIGNABLE / PARTI ».
# Methode : dans la bande de la rangee 1, on isole l'encre (lum >= fond+35) a droite de x=690,
#   on rend bbox, hauteur de capitale, couleur mediane des pixels les plus clairs, et le contraste
#   Michelson-WCAG avec le fond de rangee mesure a cote.
# REPERES (m02) : X ref 21..1058 <-> capture 18..1061 (x1,0058).
# Controle positif : l'etiquette « IL TIENT » (rangee 1, presente dans la ref ET la capture,
#   meme etat) doit rendre la meme couleur a <= 6/255 par canal. Controle negatif : une bande vide
#   de la rangee (x=380..560) doit rendre 0 px d'encre.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p): return sum(p) / 3.0

def med_rgb(im, x0, x1, y0, y1):
    px = im.load(); acc = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            for i, v in enumerate(px[x, y]): acc[i].append(v)
    return tuple(sorted(c)[len(c) // 2] for c in acc)

def rel_lum(c):
    def f(v):
        v = v / 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    r, g, b = [f(v) for v in c]
    return 0.2126 * r + 0.7152 * g + 0.0722 * b

def contraste(a, b):
    la, lb = rel_lum(a), rel_lum(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)

def texte(im, x0, x1, y0, y1, fond, nom, pref="    "):
    px = im.load(); lf = lum(fond)
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if lum(px[x, y]) - lf > 35]
    if len(pts) < 10:
        print("%s%-18s : AUCUNE encre (bande x=%d..%d)" % (pref, nom, x0, x1)); return
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    ech = [px[x, y] for x, y in pts if lum(px[x, y]) - lf > 70]
    coul = tuple(sorted(c)[len(c) // 2] for c in zip(*ech)) if ech else None
    cap = max(ys) - min(ys) + 1
    print("%s%-18s : x=%4d..%4d (L=%3d px img=%5.1f CSS)  capitale=%2d px img=%4.1f CSS  couleur=%s  contraste/fond=%.2f:1"
          % (pref, nom, min(xs), max(xs), max(xs) - min(xs) + 1, (max(xs) - min(xs) + 1) / 3.6,
             cap, cap / 3.6, coul, contraste(coul, fond) if coul else -1))

print("=== REFERENCE cadre-174 (apres l'achat, rangee 1) ===")
im = Image.open(os.path.join(BASE, "reference", "cadre-174.png")).convert("RGB")
print("  taille=%s" % (im.size,))
fond = med_rgb(im, 400, 450, 880, 940)
print("  fond de rangee =", fond)
texte(im, 540, 700, 884, 937, fond, "IL TIENT")
texte(im, 700, 1000, 884, 937, fond, "ON LE REGARDE")
print()

print("=== CAPTURE E14b 1080x1920 (apres l'achat, rangee 1) ===")
im = Image.open(os.path.join(BASE, "captures", "E14b_Renseignement_1080x1920.png")).convert("RGB")
print("  taille=%s" % (im.size,))
fond = med_rgb(im, 400, 450, 900, 960)
print("  fond de rangee =", fond)
texte(im, 580, 740, 892, 956, fond, "IL TIENT")
texte(im, 740, 1010, 892, 956, fond, "ON LE REGARDE")
print()

print("=== CAPTURE E14b 1080x2400 ===")
im = Image.open(os.path.join(BASE, "captures", "E14b_Renseignement_1080x2400.png")).convert("RGB")
print("  taille=%s" % (im.size,))
fond = med_rgb(im, 400, 450, 1000, 1060)
print("  fond de rangee =", fond)
texte(im, 580, 740, 993, 1057, fond, "IL TIENT")
texte(im, 740, 1010, 993, 1057, fond, "ON LE REGARDE")
print()

print("=== CONTROLE POSITIF : « IL A PEUR » (rangee 2) et « INJOIGNABLE » (rangee 3), ref 173 vs E14a ===")
r = Image.open(os.path.join(BASE, "reference", "cadre-173.png")).convert("RGB")
c = Image.open(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png")).convert("RGB")
print("  ref taille=%s  cap taille=%s" % (r.size, c.size))
texte(r, 500, 700, 1003, 1056, med_rgb(r, 400, 450, 995, 1060), "ref IL A PEUR")
texte(c, 540, 740, 1003, 1066, med_rgb(c, 400, 450, 1000, 1070), "cap IL A PEUR")
texte(r, 460, 700, 1121, 1175, med_rgb(r, 400, 450, 1115, 1180), "ref INJOIGNABLE")
texte(c, 500, 740, 1113, 1176, med_rgb(c, 400, 450, 1120, 1180), "cap INJOIGNABLE")
print()
print("=== CONTROLE NEGATIF : bande vide x=380..560 de la rangee 1 ===")
texte(r, 380, 500, 884, 937, med_rgb(r, 400, 450, 880, 940), "ref vide r1")
texte(c, 380, 520, 892, 956, med_rgb(c, 400, 450, 900, 960), "cap vide r1")
