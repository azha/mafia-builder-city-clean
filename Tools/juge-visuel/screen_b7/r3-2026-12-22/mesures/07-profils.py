#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""07 — profils : les grandeurs NON uniformes de l'écran, celles qu'une médiane d'aplat rate.

`.ac.parti` n'est pas la seule composition à alpha de cet écran : `.dos6` porte deux dégradés
radiaux rgba + un dégradé linéaire, `.enseigne` un dégradé, `.fen`/`.elast`/`.pann` des ombres
internes, et le chiffre des fenêtres un `text-shadow 0 0 8px #7fd4d999`. Chacun est un endroit
où l'écart d'espace de mélange (maquette sRGB / client linéaire) se verrait. On les lit ici en
PROFIL — une suite de pixels le long d'une ligne — et non en point isolé.

Contrôle POSITIF : la médiane du profil de fond doit retomber sur les jetons déjà validés.
Contrôle NÉGATIF : le profil du fond de panneau doit VARIER (c'est un dégradé) — un profil plat
                   voudrait dire que la ligne de sonde est tombée sur un aplat.
"""
import os

from _outils import CAP, REF, cerne, controle, fin, lum, ouvrir

PAS = 60


def profil_v(px, x, y0, y1, pas=PAS):
    return [(y, px[x, y]) for y in range(y0, y1, pas)]


def profil_h(px, y, x0, x1, pas=12):
    return [(x, px[x, y]) for x in range(x0, x1, pas)]


CAS = [("REF 131", os.path.join(REF, "reference-1080x2102.png")),
       ("CAP Pistes", os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png"))]
geo = {}
for nom, chemin in CAS:
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    geo[nom] = (px, x0, y0, x1, y1, x1 - x0 + 1)

print()
print("=== (a) fond du panneau `.dos6` : profil VERTICAL dans la gouttière gauche ===")
print("    (entre le liseré d'or et le bord des boîtes — aucune boîte n'y passe)")
print("    2 dégradés radiaux rgba + 1 dégradé linéaire s'y composent")
prof = {}
for nom, _ in CAS:
    px, x0, y0, x1, y1, u = geo[nom]
    x = x0 + 14
    p = profil_v(px, x, y0 + 10, y1 - 10, max(1, (y1 - y0) // 12))
    prof[nom] = [c for _, c in p]
    print(f"  {nom:11s} x={x} : " + " ".join(f"{c[0]},{c[1]},{c[2]}" for _, c in p))
    print(f"  {'':11s} en % de la hauteur : "
          + " ".join(f"{(yy - y0) / (y1 - y0) * 100:.0f}%" for yy, _ in p))

print()
print("=== (b) `.fen` col2 : profil HORIZONTAL à mi-hauteur du chiffre ===")
print("    (ombre interne `inset 0 0 10px #7fd4d91f` sur les bords + halo du text-shadow)")
for nom, yc in (("REF 131", 742), ("CAP Pistes", 820)):
    px, x0, y0, x1, y1, u = geo[nom]
    xa, xb = x0 + int(352 * u / 1000), x0 + int(652 * u / 1000)
    p = profil_h(px, yc, xa, xb, 10)
    print(f"  {nom:11s} y={yc} : " + " ".join(f"{c[0]},{c[1]},{c[2]}" for _, c in p))

print()
print("=== (c) halo du chiffre (`text-shadow: 0 0 8px #7fd4d999`) : profil VERTICAL ===")
print("    juste au-dessus du chiffre de la fenêtre 2, qui est cyan des DEUX côtés")
for nom, xc, ya, yb in (("REF 131", 540, 700, 730), ("CAP Pistes", 540, 776, 806)):
    px, x0, y0, x1, y1, u = geo[nom]
    p = profil_v(px, xc, ya, yb, 3)
    print(f"  {nom:11s} x={xc} : " + " ".join(f"{yy}:{c[0]},{c[1]},{c[2]}" for yy, c in p))

print()
print("=== contrôles ===")
for nom, _ in CAS:
    v = prof[nom]
    etendue = max(lum(c) for c in v) - min(lum(c) for c in v)
    controle(f"NÉGATIF — le fond de `.dos6` VARIE le long du profil ({nom})",
             etendue > 0.002, f"étendue de luminance {etendue:.4f}")
a, b = prof["REF 131"], prof["CAP Pistes"]
n = min(len(a), len(b))
ecarts = [max(abs(a[i][k] - b[i][k]) for k in range(3)) for i in range(n)]
controle("POSITIF — les deux profils de fond se suivent à ≤ 10/255 par canal",
         max(ecarts) <= 10, f"Δmax par point : {ecarts} (pire {max(ecarts)}/255)")
fin()
