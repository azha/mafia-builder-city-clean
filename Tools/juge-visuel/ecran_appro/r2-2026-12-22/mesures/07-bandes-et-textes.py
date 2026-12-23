#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Bandes sombres et leurs textes : bandeau de titre, plaque « La chaîne », bande basse, geste.

Encre CLAIRE sur fond SOMBRE : on compte par ligne les pixels dont L dépasse le fond de la
bande + 35, puis on groupe en lignes de texte et on mesure la bbox et l'encre (médiane des
5 % les plus CLAIRS = le cœur du glyphe, pas la frange).

Homologues à texte IDENTIQUE des deux côtés :
  « Commander de la matière première » / « Sans elle, aucun labo ne rallume… »  (réf cadre 48)
  « La chaîne » / « Chaque maillon, sa pression ; chaque liaison, son entretien. » (cadre 154)
  « EN COMMANDER » / « ça part du compte tout de suite »                        (réf cadre 48)
Échelle X = 1,000 ⇒ les largeurs d'encre se comparent en px.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

def temoins():
    """Dossier des témoins rendus (cadre-154.png, cadre-159.png) : 1er argument, ou $TEMOINS.
    Les rendre avec, depuis une COPIE de la page (cf. mesures/00-provenance.md) :
        python3 Tools/rendre-tel.py <copie>/ecrans-brennar-6.html 154 <dir>/cadre-154.png 3.6"""
    d = sys.argv[1] if len(sys.argv) > 1 else os.environ.get("TEMOINS", "")
    if not d or not os.path.isdir(d):
        print("usage : " + os.path.basename(__file__) + " <dossier-des-temoins>   (ou TEMOINS=…)")
        sys.exit(2)
    return d.rstrip("/") + "/"


S = temoins()


REF = R + "ecran_appro/reference-1080x2102.png"
MAQ = S + "cadre-154.png"
C24 = R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png"
C19 = R + "recapture-2026-12-22/E03_Chanedappro_1080x1920.png"


def fond(im, x0, y0, x1, y1):
    px = sorted(im.crop((x0, y0, x1, y1)).convert("L").getdata())
    return px[len(px) // 2]


def lignes(im, x0, x1, y0, y1, seuil, mini=4):
    g = im.convert("L")
    out, cur = [], []
    for y in range(y0, y1):
        n = sum(1 for v in g.crop((x0, y, x1, y + 1)).getdata() if v > seuil)
        if n >= mini:
            cur.append(y)
        elif cur:
            out.append((cur[0], cur[-1]))
            cur = []
    if cur:
        out.append((cur[0], cur[-1]))
    return out


def bbox(im, x0, x1, y0, y1, seuil):
    g = im.convert("L")
    xs = []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1):
            if g.getpixel((x, y)) > seuil:
                xs.append(x)
    return (min(xs), max(xs)) if xs else None


def encre(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    px.sort(key=lambda c: -(c[0] + c[1] + c[2]))
    k = max(1, len(px) // 20)
    sub = px[:k]
    return tuple(sorted(c[i] for c in sub)[len(sub) // 2] for i in range(3))


def bande(nom, path, x0, x1, y0, y1, marge=35):
    im = Image.open(path).convert("RGB")
    f = fond(im, x0, y0, x0 + 40, y0 + 10)
    print(f"--- {nom} [{path.split('/')[-1]} {im.size}] bande y {y0}..{y1}  fond L={f}  "
          f"remplissage RGB={tuple(sorted(c[k] for c in list(im.crop((x0+5,y0+3,x0+45,y0+13)).getdata()))[20] for k in range(3))}")
    for (a, b) in lignes(im, x0, x1, y0, y1, f + marge):
        bx = bbox(im, x0, x1, a, b, f + marge)
        e = encre(im, bx[0], a, bx[1] + 1, b + 1)
        print(f"     ligne y {a}..{b} h={b-a+1:3d}  x {bx[0]}..{bx[1]} (l={bx[1]-bx[0]+1:4d})  encre={e}")


print("=== BANDEAU DE TITRE ===")
bande("REF cadre48   ", REF, 40, 1040, 437, 601)
bande("CAPTURE 2400  ", C24, 40, 1040, 507, 670)
bande("CAPTURE 1920  ", C19, 40, 1040, 406, 569)

print()
print("=== PLAQUE « La chaîne » (jeu) vs BANDEAU du cadre 154 (maquette) ===")
bande("MAQUETTE c154 ", MAQ, 40, 1040, 437, 601)
bande("CAPTURE 2400  ", C24, 60, 1030, 1167, 1324)
bande("CAPTURE 1920  ", C19, 60, 1030, 1066, 1223)

print()
print("=== ÉTIQUETTE DE SECTION « LES MAILLONS » ===")
bande("MAQUETTE c154 ", MAQ, 40, 700, 630, 680)
bande("CAPTURE 2400  ", C24, 40, 700, 1360, 1410)

print()
print("=== BANDE BASSE : voix du lieutenant + geste ===")
bande("REF cadre48   ", REF, 40, 1040, 1790, 2095)
bande("CAPTURE 2400  ", C24, 40, 1040, 1864, 2145)
bande("CAPTURE 1920  ", C19, 40, 1040, 1384, 1665)
