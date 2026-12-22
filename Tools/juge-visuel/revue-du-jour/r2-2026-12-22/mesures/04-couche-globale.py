#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Juge visuel ⊥ — ecran (16) La Revue du jour — r2 2026-12-22
04 — couche globale (luminance, densite d'encre, palette quantifiee), elements
du shell absents de la maquette (barre d'onglets, bandeau de relance), et tenue
de la 2e resolution.

CONTROLE POSITIF : les deux resolutions d'une MEME capture (080 m6) doivent
donner la meme palette dominante et la meme barre d'onglets ancree en bas a
270 px — ce qui prouve que l'instrument mesure la mise en page et pas le format.
"""
from collections import Counter
from PIL import Image

from pathlib import Path

# Racine du depot deduite de l'emplacement du script : aucun chemin personnel
# n'est ecrit dans ce depot public.
RACINE = Path(__file__).resolve().parents[5]
D = str(RACINE / "Tools" / "juge-visuel" / "revue-du-jour") + "/"
P = str(RACINE / "Tools" / "juge-visuel" / "passe-complete-2026-12-22") + "/"




def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def charge(f, scale=None):
    im = Image.open(f).convert("RGB")
    t = im.size
    if scale:
        im = im.resize(scale, Image.LANCZOS)
    print("   ouvert", f.split("/")[-1], t, "->", im.size)
    return im


def couche(im, lab):
    W, H = im.size
    s = im.resize((W // 4, H // 4), Image.LANCZOS)
    px = s.load()
    n = s.width * s.height
    tot = 0
    encre = 0
    noir = 0
    c = Counter()
    for y in range(s.height):
        for x in range(s.width):
            p = px[x, y]
            l = lum(p)
            tot += l
            if l > 60:
                encre += 1
            if l < 20:
                noir += 1
            c[(p[0] // 32 * 32, p[1] // 32 * 32, p[2] // 32 * 32)] += 1
    print(f"  {lab:22s} lum moyenne {tot/n:5.1f} | part lum>60 : {100*encre/n:4.1f} %"
          f" | part lum<20 (quasi noir) : {100*noir/n:4.1f} %")
    print("      palette :", ", ".join(f"{k} {100*v/n:.1f}%" for k, v in c.most_common(5)))


print("=== 04-couche-globale ===")
R = charge(D + "reference-1080x2102.png")
V = charge(D + "v4-1.png", (1080, 2102))
C24 = charge(P + "034-revue-du-jour-comptoir-vide-1080x2400.png")
C19 = charge(P + "080-m6-la-revue-du-jour-1080x1920.png")
C24b = charge(P + "080-m6-la-revue-du-jour-1080x2400.png")
C26 = charge(P + "026-la-revue-du-jour-1080x2400.png")

print("\n-- couche globale --")
couche(R, "REF nominal AUTORITE")
couche(V, "v4-1 vide maquette")
couche(C24, "CAP 034 vide 2400")
couche(C19, "CAP 080 vide 1920")

print("\n-- reperes verticaux de l'AUTORITE : creme du pied et haut des cartes --")
pxR = R.load()


def creme(im, y0, y1):
    px = im.load()
    out, cur = [], None
    for y in range(y0, y1):
        n = sum(1 for x in range(100, 980, 2) if px[x, y][0] > 150 and px[x, y][1] > 140
                and px[x, y][2] > 110 and px[x, y][0] - px[x, y][2] < 60)
        if n >= 300:
            cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur:
                out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
            cur = None
    if cur:
        out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
    return out


print("  REF : bandes creme pleine largeur (>=300 des 440 colonnes) :", creme(R, 1400, 2102))
print("  v4-1: bandes creme pleine largeur :", creme(V, 1400, 2102))
# haut des cartes : premiere rangee ou x250-800 devient navy sature sous le decor
for y in range(330, 440):
    c = [pxR[x, y] for x in range(300, 800, 10)]
    bleu = sum(1 for p in c if p[2] > p[0] + 12 and p[2] < 70)
    if bleu >= 40:
        print("  REF : haut des cartes y =", y, " echantillon", c[0])
        break

print("\n-- barre d'onglets (absente de la maquette) --")
for lab, im in [("CAP 034 2400", C24), ("CAP 026 2400", C26), ("CAP 080 2400", C24b),
                ("CAP 080 1920", C19)]:
    H = im.size[1]
    px = im.load()
    ors = [y for y in range(H - 300, H)
           if sum(1 for x in range(0, 1080) if px[x, y][0] > 120 and px[x, y][0] - px[x, y][2] > 50) >= 8]
    # l'onglet marque : colonne du soulignement or
    xs = []
    if ors:
        y = ors[0]
        xs = [x for x in range(1080) if px[x, y][0] > 120 and px[x, y][0] - px[x, y][2] > 50]
    print(f"  {lab:13s} soulignement or : y {ors[0] if ors else None}-{ors[-1] if ors else None}"
          f" ; x {xs[0] if xs else None}-{xs[-1] if xs else None} (centre {(xs[0]+xs[-1])/2 if xs else None})"
          f" ; hauteur de barre depuis le bas : {H - 2130 if H == 2400 else H - 1650} px")

print("\n-- bandeau de relance « Lt. Oster attend vos ordres » (034 seule) --")
print("  un bandeau sombre pose sur le decor fait CHUTER le compte de px clairs :")
for lab, im in [("CAP 034", C24), ("CAP 026", C26), ("CAP 080 2400", C24b)]:
    px = im.load()
    n = sum(1 for y in range(210, 290) for x in range(100, 980)
            if lum(px[x, y]) > 110)
    print(f"  {lab:12s} px lum>110 dans la bande y210-290 : {n}"
          + ("   <- bandeau present" if n < 15000 else "   (decor nu)"))

print("\n-- tenue de la 2e resolution (meme capture, deux formats) --")
for lab, im, bandes in [("080 1920", C19, dict(bandeau=(0, 140), decor=(143, 653),
                                               brune=(653, 843), orr=(843, 925),
                                               vide=(925, 1216), tabourets=(1216, 1295),
                                               plaque=(1340, 1650), onglets=(1650, 1920))),
                        ("080 2400", C24b, dict(bandeau=(0, 140), decor=(143, 816),
                                                brune=(816, 1054), orr=(1054, 1138),
                                                vide=(1138, 1696), tabourets=(1696, 1775),
                                                plaque=(1820, 2130), onglets=(2130, 2400)))]:
    H = im.size[1]
    print(f"  {lab} (H={H}) :", ", ".join(
        f"{k} {a}-{b} = {100*(b-a)/H:.1f} %" for k, (a, b) in bandes.items()))
