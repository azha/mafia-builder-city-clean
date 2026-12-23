#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Repères : grandes frontières horizontales de la référence et des captures, et l'échelle.

usage : 01-reperes.py <cadre-48.png> <cadre-154.png>   (références re-rendues, hors dépôt)

CONTRÔLE POSITIF : le cadre 48 re-rendu doit être IDENTIQUE À 0 PIXEL au
`reference-1080x2102.png` commité — sinon l'instrument ne lit pas la même maquette.
CONTRÔLE NÉGATIF : le cadre 154 doit, lui, DIFFÉRER du même fichier (sinon le script
compare une image à elle-même sans le savoir).
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, profil_lignes, frontieres, REF48, CAP
from PIL import Image, ImageChops

c48, c154 = sys.argv[1], sys.argv[2]

print("=== images ===")
ref = ouvrir(REF48)
r48 = ouvrir(c48)
r154 = ouvrir(c154)
caps = {}
for res in ("1080x2400", "1080x1920"):
    caps[res] = ouvrir(os.path.join(CAP, f"E03_Chanedappro_{res}.png"))
    caps[res + "_bas"] = ouvrir(os.path.join(CAP, f"E03_Chanedappro_bas_{res}.png"))

print("\n=== contrôle positif / négatif de l'instrument ===")
d = ImageChops.difference(ref, r48)
n48 = sum(1 for p in d.getdata() if p != (0, 0, 0))
d2 = ImageChops.difference(ref, r154)
n154 = sum(1 for p in d2.getdata() if p != (0, 0, 0))
print(f"  POSITIF  ref commitée vs cadre 48 re-rendu : {n48} px différents (attendu 0)")
print(f"  NÉGATIF  ref commitée vs cadre 154         : {n154} px différents (attendu > 0)")
assert n48 == 0 and n154 > 0, "instrument non discriminant"

print("\n=== échelle (dossier.md) ===")
print("  RÉFÉRENCE 1080 px = 300 CSS  ⇒ ×3,6")
print("  CAPTURE   1080 px = 300 CSS  ⇒ ×3,6   ⇒ rapport X = 1,000 (px comparables en X)")
print("  en Y : gabarit 2102 px contre 2400/1920 ⇒ on ancre chaque ZONE sur le haut de sa plaque de titre")

print("\n=== grandes frontières horizontales (saut de luminance moyenne ≥ 3) ===")


def bandes(im, nom, x0=0, x1=1080):
    p = profil_lignes(im, x0, x1)
    f = frontieres(p, 3.0)
    # regrouper les frontières contiguës
    grp, cur = [], [f[0]] if f else []
    for y in f[1:]:
        if y - cur[-1] <= 2:
            cur.append(y)
        else:
            grp.append(cur); cur = [y]
    if cur:
        grp.append(cur)
    print(f"  {nom}: " + ", ".join(f"y={g[0]}..{g[-1]}(Δ{p[g[-1]]-p[g[0]-1]:+.1f})" for g in grp))
    return p


bandes(r48, "cadre 48 ")
bandes(r154, "cadre 154")
for k, im in caps.items():
    bandes(im, f"cap {k:14s}")
