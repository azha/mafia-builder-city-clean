#!/usr/bin/env python3
# Juge visuel - ecran (5) La decision du jour - r2 2026-12-22
# Mesures A/B : fond/matiere, elements absents/en trop, geometrie en % de la largeur.
# Toute grandeur horizontale est directement comparable : ref et captures font 1080 px de large.
import os
from PIL import Image

D = "/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/decision-du-jour/r2-2026-12-22"
REF = os.path.join(D, "reference-1080x2102.png")
C24 = os.path.join(D, "captures/decision-1080x2400.png")
C19 = os.path.join(D, "captures/decision-1080x1920.png")

def op(p):
    im = Image.open(p).convert("RGB")
    print("OUVERT %-30s %s" % (os.path.basename(p), im.size))
    return im

def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    n = len(px)
    r = sorted(p[0] for p in px)[n // 2]
    g = sorted(p[1] for p in px)[n // 2]
    b = sorted(p[2] for p in px)[n // 2]
    return (r, g, b)

def lum(c):
    def f(v):
        v = v / 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])

def contrast(a, b):
    la, lb = lum(a), lum(b)
    if la < lb:
        la, lb = lb, la
    return (la + 0.05) / (lb + 0.05)

def bbox(im, pred, x0=0, y0=0, x1=None, y1=None, minrun=8):
    """bbox des pixels satisfaisant pred, dans la fenetre donnee."""
    x1 = x1 or im.width
    y1 = y1 or im.height
    px = im.load()
    X0, Y0, X1, Y1 = 10 ** 9, 10 ** 9, -1, -1
    for y in range(y0, y1, 2):
        run = 0
        for x in range(x0, x1, 2):
            if pred(px[x, y]):
                run += 1
                if run >= minrun:
                    if x < X0: X0 = x - 2 * minrun
                    if x > X1: X1 = x
                    if y < Y0: Y0 = y
                    if y > Y1: Y1 = y
            else:
                run = 0
    return (X0, Y0, X1, Y1)

print("=== images ===")
ref = op(REF); c24 = op(C24); c19 = op(C19)

# ---------------------------------------------------------------- CONTROLE POSITIF
print("\n=== CONTROLE POSITIF (grandeurs attendues EGALES) ===")
# jeton rouge (pastille de l'enseigne de carte) : couleur de matiere
red_ref = med(ref, 650, 735, 690, 765)
red_c24 = med(c24, 650, 1105, 690, 1135)
print("jeton rouge   ref=%s  jeu=%s  delta=%s" % (red_ref, red_c24,
      tuple(a - b for a, b in zip(red_ref, red_c24))))
# papier de la carte (aplat creme, loin de tout bord)
pap_ref = med(ref, 300, 1230, 400, 1260)
pap_c24 = med(c24, 300, 1300, 400, 1330)
print("papier carte  ref=%s  jeu=%s  delta=%s" % (pap_ref, pap_c24,
      tuple(a - b for a, b in zip(pap_ref, pap_c24))))
# medaillon or du jeton de budget "1"
or_ref = med(ref, 855, 1215, 895, 1245)
or_c24 = med(c24, 855, 1655, 895, 1685)
print("medaillon or  ref=%s  jeu=%s  delta=%s" % (or_ref, or_c24,
      tuple(a - b for a, b in zip(or_ref, or_c24))))

# ---------------------------------------------------------------- A1 : FOND / MATIERE
print("\n=== A1 : le fond derriere la carte ===")
def is_green(c):
    return c[1] > c[0] + 25 and c[1] > c[2] + 25 and c[1] > 50
for nom, im in (("ref", ref), ("jeu2400", c24), ("jeu1920", c19)):
    bb = bbox(im, is_green, 0, 0, im.width, im.height, minrun=20)
    n = sum(1 for p in im.getdata() if is_green(p))
    pct = 100.0 * n / (im.width * im.height)
    print("%-8s bbox_vert=%s  aire verte=%.1f%% de l'ecran" % (nom, bb, pct))
print("fond a mi-hauteur de la carte :")
print("  ref      x=40 y=1100 -> %s" % (med(ref, 30, 1090, 70, 1120),))
print("  jeu2400  x=40 y=1400 -> %s" % (med(c24, 30, 1390, 70, 1420),))
print("  jeu1920  x=40 (meme %% de hauteur) -> %s" % (med(c19, 30, 1110, 70, 1140),))

# ---------------------------------------------------------------- A2 : la carte
print("\n=== A2 : geometrie de la carte (papier creme) ===")
def is_pap(c):
    return c[0] > 205 and c[1] > 190 and 130 < c[2] < 215 and c[0] - c[2] > 25
for nom, im, y0, y1 in (("ref", ref, 700, 1520), ("jeu2400", c24, 1050, 1850), ("jeu1920", c19, 840, 1480)):
    bb = bbox(im, is_pap, 60, y0, 780, y1, minrun=30)
    w = bb[2] - bb[0]; h = bb[3] - bb[1]
    print("%-8s bbox=%s  L=%d (%.1f%% largeur)  H=%d (%.1f%% hauteur)  ratio H/L=%.3f"
          % (nom, bb, w, 100.0 * w / im.width, h, 100.0 * h / im.height, h / float(w)))

# ---------------------------------------------------------------- A3 : le surtitre
print("\n=== A3 : surtitre 'CE QUI PESE LE PLUS AUJOURD'HUI' ===")
# ref : rouge sombre SUR le papier, DANS la carte
def is_rouge(c):
    return c[0] > 110 and c[0] < 190 and c[1] < 90 and c[2] < 90
bb = bbox(ref, is_rouge, 150, 840, 950, 940, minrun=4)
print("ref  (dans la carte) bbox_texte=%s  couleur=%s" % (bb, med(ref, 240, 866, 560, 872)))
# jeu : or SUR le panneau vert, HORS carte
def is_or(c):
    return c[0] > 190 and c[1] > 150 and c[2] < 140 and c[0] - c[2] > 70
bb24 = bbox(c24, is_or, 20, 1000, 1070, 1075, minrun=3)
print("jeu2400 (hors carte) bbox_texte=%s" % (bb24,))
print("   -> surtitre or sur vert, contraste = %.2f:1 (plancher 4,5:1)"
      % contrast(med(c24, 60, 1030, 80, 1050), med(c24, 40, 1120, 90, 1160)))
print("   -> surtitre ref rouge sur papier, contraste = %.2f:1"
      % contrast((165, 42, 42), pap_ref))

# ---------------------------------------------------------------- A4 : action secondaire
print("\n=== A4 : action secondaire 'LAISSER SUR LE ZINC' ===")
def is_clair(c):
    return c[0] > 185 and c[1] > 185 and c[2] > 185
# ref : bande entre la legende italique et le bandeau or
bb = bbox(ref, is_clair, 40, 1600, 1040, 1760, minrun=3)
n_ref = sum(1 for p in ref.crop((40, 1600, 1040, 1760)).getdata() if is_clair(p))
print("ref     bande y=1600..1760 : bbox texte clair=%s  pixels clairs=%d" % (bb, n_ref))
# jeu 2400 : meme bande fonctionnelle = entre legende italique et CTA or
n24 = sum(1 for p in c24.crop((40, 1930, 1040, 2020)).getdata() if is_clair(p))
bb24 = bbox(c24, is_clair, 40, 1930, 1040, 2020, minrun=3)
print("jeu2400 bande y=1930..2020 : bbox texte clair=%s  pixels clairs=%d" % (bb24, n24))
n19 = sum(1 for p in c19.crop((40, 1540, 1040, 1620)).getdata() if is_clair(p))
print("jeu1920 bande y=1540..1620 : pixels clairs=%d" % n19)

# ---------------------------------------------------------------- A5 : le CTA
print("\n=== A5 : plaque du CTA principal ===")
print("ref     fond plaque = %s   texte = %s" % (med(ref, 120, 1830, 200, 1860), med(ref, 232, 1898, 244, 1912)))
print("jeu2400 fond plaque = %s   texte = %s" % (med(c24, 120, 2050, 200, 2080), med(c24, 160, 2098, 172, 2112)))
print("ref     contraste titre CTA = %.2f:1" % contrast(med(ref, 232, 1898, 244, 1912), med(ref, 120, 1830, 200, 1860)))
print("jeu2400 contraste titre CTA = %.2f:1" % contrast(med(c24, 160, 2098, 172, 2112), med(c24, 120, 2050, 200, 2080)))

# ---------------------------------------------------------------- A6 : barre d'onglets
print("\n=== A6 : barre d'onglets en bas (EN TROP ?) ===")
for nom, im in (("ref", ref), ("jeu2400", c24), ("jeu1920", c19)):
    y = im.height - 60
    n = sum(1 for p in im.crop((0, y, im.width, im.height - 10)).getdata() if is_clair(p))
    print("%-8s pixels clairs dans les 50 px du bas = %d" % (nom, n))

# ---------------------------------------------------------------- CONTROLE NEGATIF
print("\n=== CONTROLE NEGATIF (grandeur connue DIFFERENTE : la bande HUD) ===")
print("HUD fond ref=%s jeu=%s  (meme famille attendue)" % (med(ref, 300, 10, 400, 30), med(c24, 300, 10, 400, 30)))
print("ciel ref=%s jeu=%s  (Soiree vs Aube : DOIT differer)" % (med(ref, 300, 300, 400, 340), med(c24, 300, 300, 400, 340)))
