#!/usr/bin/env python3
# m14 — LE PIED QUI DIT LE PRIX : les deux lignes, le montant en OR, et les contrastes imposes
#        par la doctrine (>= 3:1 grands textes, >= 4,5:1 petits) mesures SUR L'ART REEL.
# Methode : dans la bande du pied, on segmente l'encre par couleur : « or » (r-b >= 45) = le montant,
#   « gris » = le reste de la phrase. Contraste WCAG calcule contre le fond mesure a 3 px de l'encre.
# REPERES (m02) : X ref 21..1058 <-> capture 18..1061.
# Controle positif : le montant doit etre OR (famille jaune/or, r > g > b) dans la ref ET la capture
#   — doctrine « un montant d'argent se lit en or ». Controle negatif : la bande du pied privee de
#   sa partie montant (x limite au debut de phrase) ne doit rendre AUCUN pixel or.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p): return sum(p) / 3.0
def est_or(p): return p[0] >= 110 and p[0] - p[2] >= 45

def med_rgb_pts(pts):
    return tuple(sorted(c)[len(c) // 2] for c in zip(*pts)) if pts else None

def rel_lum(c):
    def f(v):
        v = v / 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    r, g, b = [f(v) for v in c]
    return 0.2126 * r + 0.7152 * g + 0.0722 * b

def contraste(a, b):
    la, lb = rel_lum(a), rel_lum(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)

def pied(path, bandes, etiquette):
    im = Image.open(path).convert("RGB")
    px = im.load()
    print("%-18s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    for nom, (y0, y1) in bandes.items():
        fondpts = [px[x, y] for y in range(y0 - 12, y0 - 4) for x in range(250, 850, 3)]
        fond = med_rgb_pts(fondpts)
        lf = lum(fond)
        ors, gris = [], []
        xo = []
        for y in range(y0, y1):
            for x in range(200, 900):
                p = px[x, y]
                if lum(p) - lf > 45:
                    (ors if est_or(p) else gris).append(p)
                    if est_or(p): xo.append(x)
        co, cg = med_rgb_pts(ors), med_rgb_pts(gris)
        print("    %-10s y=%4d..%4d  fond=%s" % (nom, y0, y1, fond))
        print("        montant OR : %d px  couleur=%s  contraste=%s  (or ? %s)  x=%s..%s"
              % (len(ors), co, ("%.2f:1" % contraste(co, fond)) if co else "n/a",
                 "OUI" if co and co[0] > co[1] > co[2] else "NON", min(xo) if xo else "-", max(xo) if xo else "-"))
        print("        texte gris : %d px  couleur=%s  contraste=%s"
              % (len(gris), cg, ("%.2f:1" % contraste(cg, fond)) if cg else "n/a"))
    print()

print("=== REFERENCE ===")
pied(os.path.join(BASE, "reference", "cadre-173.png"), {"ligne 1": (2015, 2042)}, "ref 173 (1 ligne)")
pied(os.path.join(BASE, "reference", "cadre-174.png"), {"ligne 1": (1983, 2010), "ligne 2": (2015, 2046)}, "ref 174 (2 lignes)")

print("=== CAPTURES 1080x1920 ===")
pied(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), {"ligne 1": (1594, 1625)}, "E14a (1 ligne)")
pied(os.path.join(BASE, "captures", "E14b_Renseignement_1080x1920.png"), {"ligne 1": (1567, 1597), "ligne 2": (1598, 1625)}, "E14b (2 lignes)")

print("=== CAPTURES 1080x2400 ===")
pied(os.path.join(BASE, "captures", "E14b_Renseignement_1080x2400.png"), {"ligne 1": (2047, 2077), "ligne 2": (2078, 2105)}, "E14b 2400")

print("=== CONTROLE NEGATIF : bande du pied limitee a x=200..480 (avant le montant) ===")
im = Image.open(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png")).convert("RGB")
px = im.load()
n = sum(1 for y in range(1594, 1625) for x in range(200, 480) if est_or(px[x, y]) and lum(px[x, y]) > 60)
print("    taille=%s  pixels or trouves dans x=200..480 : %d (attendu 0)" % (im.size, n))
