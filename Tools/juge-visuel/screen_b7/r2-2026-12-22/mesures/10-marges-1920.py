#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""1920 vs 2400 : la marge de 13 px CSS entre le cerne dore et la plaque de titre.
Reference CSS : .cerne inset 5px ; .enseigne margin 13px  =>  8 px CSS (28.8 px) de fond
visible entre le trait dore et le bord #2a3648 de la plaque.
Controle positif : la mesure doit rendre 8,0 px CSS sur la REFERENCE rendue (cadre 131).
Controle negatif : si l'instrument rendait la meme valeur partout, il ne mesurerait rien ;
                   les deux hauteurs DOIVENT se separer."""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
RAC = os.path.abspath(os.path.join(ICI, ".." , "..", "..", "..", ".."))   # racine du depot client
REF = os.path.join(RAC, "Tools/juge-visuel/screen_b7/reference-1080x2102.png")
CAPD = os.path.join(RAC, "Tools/juge-visuel/recapture-2026-12-22")
OR = (176, 141, 62)
BORD = (42, 54, 72)


def pr(c, t, tol):
    return max(abs(c[i] - t[i]) for i in range(3)) <= tol


def ligne_or_haute(px, W, H):
    for y in range(H):
        if sum(1 for x in range(120, W - 120, 5) if pr(px[x, y], OR, 14)) > 150:
            return y
    return None


def premier_bord(px, x, y0, H):
    for y in range(y0, min(y0 + 300, H)):
        if pr(px[x, y], BORD, 24):
            return y
    return None


def marges_laterales(px, y, W):
    """x du montant dore gauche/droit et x du bord #2a3648 de la plaque, sur une ligne y."""
    g = next((x for x in range(0, 120) if pr(px[x, y], OR, 14)), None)
    d = next((x for x in range(W - 1, W - 120, -1) if pr(px[x, y], OR, 14)), None)
    bg = next((x for x in range(g + 2, g + 160) if pr(px[x, y], BORD, 24)), None) if g else None
    bd = next((x for x in range(d - 2, d - 160, -1) if pr(px[x, y], BORD, 24)), None) if d else None
    return g, bg, d, bd


CAS = [("REFERENCE cadre 131", REF),
       ("CAP Vide    2400", os.path.join(CAPD, "E12_Dossier_Vide_1080x2400.png")),
       ("CAP Pistes  2400", os.path.join(CAPD, "E12_Dossier_Pistes_1080x2400.png")),
       ("CAP Acteurs 2400", os.path.join(CAPD, "E12_Dossier_Acteurs_1080x2400.png")),
       ("CAP Vide    1920", os.path.join(CAPD, "E12_Dossier_Vide_1080x1920.png")),
       ("CAP Pistes  1920", os.path.join(CAPD, "E12_Dossier_Pistes_1080x1920.png")),
       ("CAP Acteurs 1920", os.path.join(CAPD, "E12_Dossier_Acteurs_1080x1920.png"))]

print("marge HAUTE attendue : 8,00 px CSS (28,8 px image) entre le trait dore et la plaque")
for nom, p in CAS:
    im = Image.open(p).convert("RGB")
    px = im.load()
    W, H = im.size
    yo = ligne_or_haute(px, W, H)
    yb = premier_bord(px, 540, yo + 1, H)
    g, bg, d, bd = marges_laterales(px, yo + 60, W)
    print("  %-20s %s  trait_or y=%-5d plaque y=%-5d  MARGE HAUTE=%2d px (%.2f CSS)"
          % (nom, im.size, yo, yb, yb - yo - 2, (yb - yo - 2) / 3.6))
    print("      %-20s montant G x=%s -> plaque x=%s (%.2f CSS) | montant D x=%s -> plaque x=%s (%.2f CSS)"
          % ("", g, bg, (bg - g - 3) / 3.6 if bg and g else -1,
             d, bd, (d - bd - 3) / 3.6 if bd and d else -1))
