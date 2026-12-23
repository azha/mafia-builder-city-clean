#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""14 — Trois choses que 01-13 n'avaient pas mesurees :
  (A) les FONDS du panneau, bande par bande (« fond, matiere » est dans la
      definition A/B : on ne peut pas l'affirmer egal sans l'avoir echantillonne) ;
  (B) le HALO des tuiles de compteurs : 04 avait (22,36,45) vs (16,19,27) entre
      les chiffres, 05 l'avait « corrige » par un coin — on profile la tuile 3,
      dont la valeur « 00 » est IDENTIQUE dans les deux (temoin exact) ;
  (C) le voile de `F1` est-il eteint en fin de course ? Le cerne dore de la breve
      de `_bas` est a 36 px du bord interne, donc dans la rampe.

Controle positif : les bandes hors zone elastique doivent concorder.
Controle negatif : la tuile (fond + halo) doit differer du fond du panneau.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
}
# origine = haut du cerne ; REF 452, CAP 522
O = {"REF125": 452, "CAP2400": 522, "CAP2400b": 522}


def med(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(c[i] for c in pts)[len(pts) // 2] for i in range(3))


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== (A) FONDS DU PANNEAU, bandes homologues (offsets depuis le haut du cerne) ==")
    bandes = [
        ("cerne -> plaque        (+10..+26)", 10, 26, 200, 880),
        ("plaque, interieur      (+40..+55)", 40, 55, 200, 880),
        ("filet -> tuiles        (+200..+218)", 200, 218, 200, 880),
        ("entre tuile 1 et 2     (+240..+320)", 240, 320, 365, 379),
        ("tuiles -> liste        (+348..+366)", 348, 366, 200, 880),
        ("gouttiere gauche liste (+700..+760)", 700, 760, 58, 74),
    ]
    print(f"  {'bande':38s} {'REF125':>16s} {'CAP2400':>16s}  delta")
    for nom, d0, d1, x0, x1 in bandes:
        a = med(ims["REF125"], x0, O["REF125"] + d0, x1, O["REF125"] + d1)
        b = med(ims["CAP2400"], x0, O["CAP2400"] + d0, x1, O["CAP2400"] + d1)
        dl = tuple(b[i] - a[i] for i in range(3))
        print(f"  {nom:38s} {str(a):>16s} {str(b):>16s}  {dl}")
    print()
    print("  bas du panneau (origine = bas du cerne : REF 2077, CAP 2133)")
    for nom, d0, d1, x0, x1 in (("liste -> CTA   (-32..-16)", -32, -16, 200, 880),
                                ("CTA, interieur (-150..-130)", -150, -130, 100, 300),
                                ("CTA -> note    (-74..-62)", -74, -62, 200, 880),
                                ("note -> cerne  (-28..-12)", -28, -12, 200, 880)):
        a = med(ims["REF125"], x0, 2077 + d0, x1, 2077 + d1)
        b = med(ims["CAP2400"], x0, 2133 + d0, x1, 2133 + d1)
        print(f"  {nom:38s} {str(a):>16s} {str(b):>16s}  "
              f"{tuple(b[i]-a[i] for i in range(3))}")
    print()

    print("== (B) HALO DE TUILE : profil horizontal de la tuile 3 ('00' dans les deux) ==")
    print("  tuile 3 : REF x 718..1029 y 679..792 | CAP x 719..1033 y 750..863")
    print("  profil a mi-hauteur des chiffres, ligne du haut de la tuile + 12 px")
    for k, x0, x1, yt in (("REF125", 718, 1029, 679), ("CAP2400", 719, 1033, 750)):
        im = ims[k]
        px = im.load()
        y = yt + 12
        ech = [(x, px[x, y]) for x in range(x0 + 4, x1 - 3, 26)]
        print(f"  {k:8s} y={y} : " + " ".join(f"{x}:{p}" for x, p in ech))
    print("  profil VERTICAL au centre de la tuile 3, hors chiffres (x = x0+20)")
    for k, x0, yt, yb in (("REF125", 718, 679, 792), ("CAP2400", 719, 750, 863)):
        px = ims[k].load()
        print(f"  {k:8s} : " + " ".join(f"+{d}:{px[x0+20, yt+d]}" for d in range(4, 112, 12)))
    print("  CONTROLE NEGATIF tuile vs fond du panneau :")
    print("   REF125  tuile(760,735)", med(ims["REF125"], 755, 730, 766, 741),
          " panneau(760,660)", med(ims["REF125"], 755, 655, 766, 666))
    print("   CAP2400 tuile(760,806)", med(ims["CAP2400"], 755, 801, 766, 812),
          " panneau(760,731)", med(ims["CAP2400"], 755, 726, 766, 737))
    print()

    print("== (C) LE VOILE EST-IL ETEINT EN FIN DE COURSE ? ==")
    im = ims["CAP2400b"]
    px = im.load()
    print("  bord interne bas = 1928 ; cerne dore de la breve a 1890..1892 (36 px du bas)")
    print("   cerne dore de la breve, _bas, y=1891 x 300..900 :",
          med(im, 300, 1890, 900, 1893))
    print("   meme cerne LOIN du bas (haut de la breve), y=1789 :",
          med(im, 300, 1788, 900, 1791))
    print("   reference, cerne de la breve, y=1204 :",
          med(ims["REF125"], 300, 1203, 900, 1206))
    print("   fond sous la breve (x=90) : " +
          " ".join(f"-{d}:{px[90, 1928-d]}" for d in (4, 12, 20, 28, 36, 44)))
    print("  (si le cerne sort a pleine valeur (176,141,62) a 36 px du bas,")
    print("   le voile est desactive ou tres reduit en fin de course)")


if __name__ == "__main__":
    main()
