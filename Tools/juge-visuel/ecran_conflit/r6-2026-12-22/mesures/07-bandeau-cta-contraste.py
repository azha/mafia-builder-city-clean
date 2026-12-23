#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""07 — Bandeau du bas, bouton CTA, contrastes, palette globale.

Contrôle POSITIF : le liseré or du CTA, attendu ÉGAL réf/jeu (médiane 3x20 sur le liseré haut).
Contrôle NÉGATIF : le contraste du sous-titre sur son fond doit être NETTEMENT inférieur à
                   celui du titre — sinon le calcul de contraste ne discrimine pas.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 07 — bandeau bas, CTA, contrastes, palette ===")


def boite_cta(im, y0, y1):
    """Le bouton est un rectangle à liseré olive/or : on le cerne par son liseré."""
    px = im.load()
    test = lambda c: 70 < c[0] < 190 and 55 < c[1] < 160 and c[2] < 110 and c[0] - c[2] > 25
    return encre_bbox(im, 20, y0, 1060, y1, test)


print("\n-- frontière corps → bandeau du bas (colonne x=20, hors cartes) --")
for nom, ch, depart in (("RÉF cadre 59", REF, 1600), ("CAP 1080x2400", CAP24, 1700), ("CAP 1920", CAP19, 1250)):
    im = ouvrir(ch); px = im.load()
    front = None
    for y in range(depart, im.size[1] - 3):
        c = px[20, y]
        if c[2] - c[0] >= 5:
            front = y; break
    c1, _ = mediane(im, 10, front - 24, 34, front - 4)
    c2, _ = mediane(im, 10, front + 4, 34, front + 24)
    print(f"   {nom}: y={front}   corps au-dessus={c1}   bandeau en dessous={c2}")

print("\n-- bouton CTA --")
for nom, ch, y0, y1 in (("RÉF cadre 59", REF, 1900, 2080), ("CAP 1080x2400", CAP24, 1960, 2140),
                        ("CAP 1920", CAP19, 1480, 1660)):
    im = ouvrir(ch)
    bb, n = boite_cta(im, y0, y1)
    print(f"   {nom}: bbox={bb}  {bb[2]-bb[0]+1}x{bb[3]-bb[1]+1} px")
    lis, _ = mediane(im, bb[0] + 60, bb[1], bb[0] + 80, bb[1] + 3)
    rempl, _ = mediane(im, bb[0] + 400, bb[1] + 30, bb[0] + 450, bb[1] + 60)
    print(f"      contrôle positif — liseré or (médiane 20x3)={lis}   remplissage du bouton={rempl}")

print("\n-- contrastes (encre la plus sombre/claire vs médiane du fond local) --")
CT = [("RÉF titre", REF, 55, 485, 500, 515, 55, 440, 60, 468),
      ("CAP titre", CAP24, 52, 557, 497, 572, 52, 512, 60, 540),
      ("RÉF sous-titre", REF, 55, 547, 497, 560, 55, 440, 60, 468),
      ("CAP sous-titre", CAP24, 52, 602, 497, 615, 52, 512, 60, 540),
      ("RÉF label 4 familles", REF, 56, 878, 400, 890, 700, 860, 800, 890),
      ("CAP label 4 familles", CAP24, 53, 930, 400, 945, 760, 930, 860, 950)]
for nom, ch, tx0, ty0, tx1, ty1, fx0, fy0, fx1, fy1 in CT:
    im = ouvrir(ch); px = im.load()
    fond, _ = mediane(im, fx0, fy0, fx1, fy1)
    vals = sorted((sum(px[x, y]) / 3, (x, y)) for y in range(ty0, ty1) for x in range(tx0, tx1))
    enc = px[vals[-1][1][0], vals[-1][1][1]]           # le pixel d'encre le plus clair (texte clair)
    print(f"   {nom}: encre={enc}  fond={fond}  contraste={contraste(enc, fond):.2f}:1")

print("\n-- palette globale (quantification 8 couleurs sur la moitié haute du corps) --")
for nom, ch, y0, y1 in (("RÉF cadre 59", REF, 430, 1640), ("CAP 1080x2400", CAP24, 505, 1700)):
    im = ouvrir(ch)
    reg = im.crop((0, y0, 1080, y1)).resize((216, (y1 - y0) // 5))
    q = reg.quantize(colors=6).convert("RGB")
    cols = sorted(q.getcolors(100000), reverse=True)
    tot = sum(c for c, _ in cols)
    print(f"   {nom} (zone y {y0}..{y1}) :")
    for c, rgb in cols[:6]:
        print(f"      {rgb}  {100.0*c/tot:5.1f} %")
