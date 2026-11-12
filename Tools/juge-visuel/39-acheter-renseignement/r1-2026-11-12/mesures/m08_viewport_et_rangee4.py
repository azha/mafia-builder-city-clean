#!/usr/bin/env python3
# m08 — remplace m05/m06 (dont le controle positif avait echoue) et borne m07.
# (1) BAS DU VIEWPORT DE LA LISTE, par un marqueur stable : la colonne x=60..80 vaut
#     lum ~13,0 a l'INTERIEUR de la boite liste (fond quasi noir) et ~15,3 a l'EXTERIEUR
#     (fond du grand panneau). On prend le premier y ou la valeur passe au-dessus de 14,5
#     et y RESTE 10 lignes -> bas du viewport.
# (2) part visible de la rangee 4, bornee par ce bas.
# (3) encre des 3 contenus de la rangee 4, BORNEE au viewport (correction de m07).
# Controle positif : sur les REFERENCES le meme detecteur doit rendre le bas de la boite liste
#     deja trouve par un AUTRE instrument (m04, seuil de largeur) : 1540 pour cadre-173/174,
#     1674 pour cadre-175/176. Deux instruments independants qui concordent.
# Controle negatif : lance sur une colonne du decor (x=5..12) il ne doit rien rendre de credible.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def med(im, y, x0, x1):
    px = im.load()
    v = sorted((px[x, y][0] + px[x, y][1] + px[x, y][2]) / 3.0 for x in range(x0, x1))
    return v[len(v) // 2]

def bas_viewport(im, y0, y1, x0=60, x1=80, seuil=14.5, n=10):
    serie = [(y, med(im, y, x0, x1)) for y in range(y0, min(y1, im.size[1]))]
    for i, (y, v) in enumerate(serie):
        if v > seuil and all(w > seuil for _, w in serie[i:i + n]):
            return y - 1
    return None

def encre(im, x0, x1, y0, y1, seuil=32):
    px = im.load()
    return sum(1 for y in range(max(0, y0), min(im.size[1], y1))
                 for x in range(max(0, x0), min(im.size[0], x1))
                 if sum(px[x, y]) / 3.0 >= seuil)

def xmap(xr):
    return int(round(18 + (xr - 21) * (1044.0 / 1038.0)))

BOITES = {"nom": (190, 330, 24, 56), "identifiant": (190, 340, 60, 92), "etat PARTI": (880, 990, 40, 76)}

print("### (1) CONTROLE POSITIF : bas de la boite liste en REFERENCE ###")
print("    (attendu, trouve par m04 avec un AUTRE instrument : 1540 / 1540 / 1674 / 1674)")
for f, att in (("cadre-173.png", 1540), ("cadre-174.png", 1540), ("cadre-175.png", 1674), ("cadre-176.png", 1674)):
    im = Image.open(os.path.join(BASE, "reference", f)).convert("RGB")
    b = bas_viewport(im, 1330, 1800)
    print("    %-14s taille=%s  bas detecte=%s  attendu=%d  ecart=%s" %
          (f, im.size, b, att, (b - att) if b else "n/a"))

print()
print("### (2)(3) CAPTURES 1080x1920 — rangee 4 bornee au viewport ###")
HAUT, HROW = 1206, 100
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a"), ("E14b_Renseignement_1080x1920.png", "E14b"),
             ("E14c_Renseignement_1080x1920.png", "E14c"), ("E14d_Renseignement_1080x1920.png", "E14d")):
    im = Image.open(os.path.join(BASE, "captures", f)).convert("RGB")
    b = bas_viewport(im, 1200, 1400)
    vis = b - HAUT + 1
    print("  %s  <- %s  taille=%s" % (e, f, im.size))
    print("    bas du viewport y=%d ; rangee 4 y=%d..%d (h=%d attendue) -> %d px visibles = %.0f %% ; COUPEE de %.0f %%"
          % (b, HAUT, HAUT + HROW - 1, HROW, vis, 100.0 * vis / HROW, 100.0 - 100.0 * vis / HROW))
    for nom, (xa, xb, ya, yb) in BOITES.items():
        X0, X1 = xmap(xa), xmap(xb)
        Y0 = HAUT + int(round(ya * HROW / 108.0))
        Y1 = min(HAUT + int(round(yb * HROW / 108.0)), b + 1)
        if Y1 <= Y0:
            print("    %-12s : ENTIEREMENT HORS VIEWPORT (boite y=%d..%d, viewport s'arrete a %d)" %
                  (nom, Y0, HAUT + int(round(yb * HROW / 108.0)), b))
            continue
        n = encre(im, X0, X1, Y0, Y1)
        part = 100.0 * (Y1 - Y0) / max(1, int(round((yb - ya) * HROW / 108.0)))
        print("    %-12s : encre=%5d px sur la fraction de boite dans le viewport (%.0f %% de la boite) %s"
              % (nom, n, part, "-> RIEN DE LISIBLE" if n < 20 else ""))
    print()

print("### CAPTURES 1080x2400 ###")
H2 = 1307
for f, e in (("E14a_Renseignement_1080x2400.png", "E14a"), ("E14b_Renseignement_1080x2400.png", "E14b"),
             ("E14c_Renseignement_1080x2400.png", "E14c"), ("E14d_Renseignement_1080x2400.png", "E14d")):
    im = Image.open(os.path.join(BASE, "captures", f)).convert("RGB")
    b = bas_viewport(im, 1301, 1900)
    vis = b - H2 + 1
    print("  %s <- %s taille=%s : bas viewport y=%d ; rangee 4 y=%d..%d -> %d px = %.0f %% visibles"
          % (e, f, im.size, b, H2, H2 + HROW - 1, vis, 100.0 * vis / HROW))

print()
print("### CONTROLE NEGATIF : detecteur sur la colonne du decor x=5..12 (E14a 1920) ###")
im = Image.open(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png")).convert("RGB")
print("    bas detecte =", bas_viewport(im, 1200, 1400, 5, 12), "(lum du decor =", "%.1f)" % med(im, 1200, 5, 12))
