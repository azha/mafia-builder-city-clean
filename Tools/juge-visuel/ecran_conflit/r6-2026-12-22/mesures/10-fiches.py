#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""10 — Fiches des parties non couvertes par 01-09 : portrait, bande de titre, libellé du CTA,
note du geste, barre d'onglets, et les bandes de texte des cartes 1 et 2.

Toute bbox est donnée en px ET en % de la largeur d'écran (1080 px des deux côtés).

Contrôle POSITIF : le disque du portrait, attendu identique (taille ET couleur).
Contrôle NÉGATIF : la bande de titre, dont on SAIT qu'elle diffère (la frontière basse est un
                   liseré (61,48,36) repérable des deux côtés) — l'instrument doit la voir.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 10 — fiches complémentaires ===")
W = 1080
pc = lambda v: f"{100.0*v/W:.1f} %"


def bandes(im, x0, x1, y0, y1, s, mini=4):
    px = im.load(); out = []; d = None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if sum(px[x, y]) / 3 > s)
        if n > 0 and d is None:
            d = y
        elif n == 0 and d is not None:
            if y - d >= mini:
                out.append((d, y - 1))
            d = None
    if d is not None and y1 - d >= mini:
        out.append((d, y1 - 1))
    return out


print("\n-- portrait de la plaque (contrôle POSITIF) --")
for nom, ch, pa, pb in (("RÉF", REF, 643, 840), ("CAP", CAP24, 725, 919)):
    im = ouvrir(ch)
    bb, n = encre_bbox(im, 60, pa + 6, 230, pb - 6, lambda c: sum(c) / 3 < 225)
    c, _ = mediane(im, bb[0] + 10, (bb[1] + bb[3]) // 2 - 8, bb[0] + 30, (bb[1] + bb[3]) // 2 + 8)
    print(f"   {nom}: disque bbox={bb}  {bb[2]-bb[0]+1}x{bb[3]-bb[1]+1} px "
          f"(⌀ {pc(bb[2]-bb[0]+1)} de l'écran)  couleur={c}  encre={n}")

print("\n-- bande de titre : du haut du brun au liseré bas (contrôle NÉGATIF) --")
for nom, ch, d in (("RÉF", REF, 380), ("CAP", CAP24, 440)):
    im = ouvrir(ch); px = im.load()
    haut = bas = None
    prev = px[20, d]
    for y in range(d, d + 400):
        c = px[20, y]
        if haut is None and c[0] - c[2] >= 6:          # le brun : R > B
            haut = y
        if haut and c[0] > 55 and c[1] > 42 and c[2] < 45:   # liseré (61,48,36)
            bas = y; break
        prev = c
    print(f"   {nom}: bande y {haut}..{bas-1}  hauteur={bas-haut} px ; liseré bas à y={bas} "
          f"({px[20,bas]})")
    # où tombe le bloc titre+sous-titre DANS la bande ?
    tt = {"RÉF": (479, 566), "CAP": (551, 622)}[nom]
    print(f"      bloc titre+sous-titre y {tt[0]}..{tt[1]} ⇒ vide AU-DESSUS={tt[0]-haut} px, "
          f"vide EN DESSOUS={bas-1-tt[1]} px")

print("\n-- libellé du CTA et note du geste --")
ORR = lambda c: c[0] > 130 and c[1] > 95 and c[2] < 100
for nom, ch, y0, y1 in (("RÉF", REF, 1938, 2043), ("CAP", CAP24, 1992, 2098)):
    im = ouvrir(ch)
    bb, n = encre_bbox(im, 70, y0 + 8, 620, y1 - 8, ORR)
    print(f"   {nom}: libellé or bbox={bb}  largeur={bb[2]-bb[0]+1} px ({pc(bb[2]-bb[0]+1)})  "
          f"hauteur de capitale={bb[3]-bb[1]+1} px  encre={n}")
    bb2, n2 = encre_bbox(im, 640, y0 + 8, 1010, y1 - 8, lambda c: sum(c) / 3 > 95)
    print(f"      note « pas de rappel possible » bbox={bb2}  largeur={bb2[2]-bb2[0]+1} px  "
          f"hauteur de capitale={bb2[3]-bb2[1]+1} px")

print("\n-- réplique du bandeau bas (italique) --")
for nom, ch, y0, y1 in (("RÉF", REF, 1790, 1930), ("CAP", CAP24, 1900, 1985)):
    im = ouvrir(ch)
    bs = bandes(im, 50, 1030, y0, y1, 95, 6)
    print(f"   {nom}: {len(bs)} ligne(s) {bs}")
    for a, b in bs:
        bb, _ = encre_bbox(im, 40, a, 1040, b + 1, lambda c: sum(c) / 3 > 95)
        print(f"      y {a}..{b}  x {bb[0]}..{bb[2]}  largeur={bb[2]-bb[0]+1} px ({pc(bb[2]-bb[0]+1)})")

print("\n-- bandes de texte DANS les cartes 1 et 2 (colonne du nom, x 200..790) --")
for nom, ch, cartes in (("RÉF", REF, [(925, 1085), (1112, 1262)]),
                        ("CAP", CAP24, [(976, 1132), (1157, 1312)])):
    im = ouvrir(ch)
    for k, (a, b) in enumerate(cartes):
        bs = bandes(im, 200, 790, a, b, 75, 5)
        print(f"   {nom} carte {k+1}: {len(bs)} bandes {bs}")
        for u, v in bs:
            bb, _ = encre_bbox(im, 195, u, 800, v + 1, lambda c: sum(c) / 3 > 75)
            print(f"      y {u}..{v}  h={v-u+1}  x {bb[0]}..{bb[2]}  largeur={bb[2]-bb[0]+1} px")

print("\n-- barre d'onglets du shell (EN TROP vs le gabarit 9:17,5) --")
for nom, ch in (("CAP 2400", CAP24), ("CAP 1920", CAP19)):
    im = ouvrir(ch); H = im.size[1]
    bb, n = encre_bbox(im, 0, H - 180, 1080, H, lambda c: sum(c) / 3 > 95)
    print(f"   {nom}: libellés d'onglets bbox={bb}  largeur={bb[2]-bb[0]+1} px ({pc(bb[2]-bb[0]+1)})  "
          f"bas d'encre y={bb[3]} / bas d'image y={H-1} ⇒ marge={H-1-bb[3]} px, rien de coupé")
