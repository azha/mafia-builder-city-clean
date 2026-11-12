#!/usr/bin/env python3
# m15 — CONTRASTE DU PIED, estimateur robuste (m14 prenait la mediane de TOUTE l'encre,
#        franges d'anti-crenelage comprises, ce qui sous-estime la couleur du texte).
# Ici : couleur du texte = 90e centile de luminance des pixels d'encre (le COEUR du glyphe,
#        a >= 0 px du bord puisqu'on prend les plus clairs) ; fond = mediane d'une fenetre
#        de la MEME bande, a >= 3 px de tout glyphe (colonnes sans encre).
# Doctrine : >= 4,5:1 pour les petits textes, >= 3:1 pour les grands, sur l'art reel.
# Controle positif : sur la REFERENCE, le meme estimateur doit rendre un contraste >= 4,5:1
#   (la maquette est tenue pour conforme) ; s'il rend moins, c'est l'estimateur qui est faux.
# Controle negatif : applique au montant OR (tres contraste) il doit rendre > 10:1.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p): return sum(p) / 3.0

def rel_lum(c):
    def f(v):
        v = v / 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    r, g, b = [f(v) for v in c]
    return 0.2126 * r + 0.7152 * g + 0.0722 * b

def contraste(a, b):
    la, lb = rel_lum(a), rel_lum(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)

def mesure(path, y0, y1, xa, xb, etiquette, exclure_or=True):
    im = Image.open(path).convert("RGB")
    px = im.load()
    # fond : colonnes de la bande totalement sans encre
    cols_vides = []
    for x in range(xa, xb):
        if max(lum(px[x, y]) for y in range(y0, y1)) < 45:
            cols_vides.append(x)
    fondpts = [px[x, y] for x in cols_vides for y in range(y0, y1)]
    fond = tuple(sorted(c)[len(c) // 2] for c in zip(*fondpts)) if fondpts else None
    enc = []
    for y in range(y0, y1):
        for x in range(xa, xb):
            p = px[x, y]
            if lum(p) > 60:
                if exclure_or and p[0] - p[2] >= 45:
                    continue
                enc.append(p)
    enc.sort(key=lum)
    coeur = enc[int(0.90 * (len(enc) - 1))] if enc else None
    print("%-26s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    print("    bande y=%4d..%4d x=%4d..%4d ; %d colonnes vides pour le fond" % (y0, y1, xa, xb, len(cols_vides)))
    print("    fond=%s  texte(90e centile)=%s  CONTRASTE=%.2f:1   %s"
          % (fond, coeur, contraste(coeur, fond),
             "OK (>= 4,5:1)" if contraste(coeur, fond) >= 4.5 else "<<< SOUS 4,5:1"))
    return contraste(coeur, fond)

print("=== CONTROLE POSITIF — REFERENCE (doit passer 4,5:1) ===")
mesure(os.path.join(BASE, "reference", "cadre-173.png"), 2015, 2042, 270, 820, "ref173 pied ligne 1")
mesure(os.path.join(BASE, "reference", "cadre-174.png"), 2015, 2046, 200, 880, "ref174 pied ligne 2")
print()
print("=== CAPTURES 1080x1920 ===")
mesure(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 1594, 1625, 280, 800, "E14a pied ligne 1")
mesure(os.path.join(BASE, "captures", "E14b_Renseignement_1080x1920.png"), 1567, 1597, 280, 800, "E14b pied ligne 1")
mesure(os.path.join(BASE, "captures", "E14b_Renseignement_1080x1920.png"), 1600, 1625, 200, 890, "E14b pied ligne 2")
print()
print("=== CAPTURES 1080x2400 ===")
mesure(os.path.join(BASE, "captures", "E14b_Renseignement_1080x2400.png"), 2047, 2077, 280, 800, "E14b2400 pied ligne 1")
mesure(os.path.join(BASE, "captures", "E14b_Renseignement_1080x2400.png"), 2080, 2105, 200, 890, "E14b2400 pied ligne 2")
print()
print("=== CONTROLE NEGATIF — le montant OR seul (doit depasser 10:1) ===")
mesure(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 1594, 1625, 565, 668, "E14a montant 8 000 EUR", exclure_or=False)
mesure(os.path.join(BASE, "reference", "cadre-173.png"), 2015, 2042, 540, 640, "ref173 montant 8 000 EUR", exclure_or=False)
