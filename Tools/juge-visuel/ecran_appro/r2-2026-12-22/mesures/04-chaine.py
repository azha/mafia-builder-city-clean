#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""La CHAÎNE : plaque de titre, étiquette de section, cartes de maillon, pastille, pilule.

Témoin de la maquette : cadre 154 « ㉚ La chaîne vue du graphe » (rendu dans le scratchpad par
`rendre-tel.py <page> 154 <sortie> 3.6` ; le même script rend le cadre 48 BIT-À-BIT identique à
`reference-1080x2102.png`, sha256 78b869ad… — c'est le contrôle positif de l'instrument de rendu).
Le cadre 154 n'est pas livré dans le dossier : il est rendu ici parce que la capture porte un bloc
« La chaîne / LES MAILLONS » qui n'a AUCUN homologue dans le cadre 48.

Échelle X = 1,000 des deux côtés (1080 px = 300 CSS) ⇒ largeurs et épaisseurs comparables en px.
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


MAQ = S + "cadre-154.png"
CAP = R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png"
BAS = R + "recapture-2026-12-22/E03_Chanedappro_bas_1080x2400.png"


def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    return tuple(sorted(c[k] for c in px)[len(px) // 2] for k in range(3))


def cartes(im, y0, y1, xprobe=200, seuil=8):
    """bandes verticales où la colonne xprobe est plus claire que le fond de page."""
    g = im.convert("L")
    fond = sorted(g.crop((5, y0, 25, y1)).getdata())[(y1 - y0) * 20 // 2]
    out, cur = [], None
    for y in range(y0, y1):
        v = g.getpixel((xprobe, y))
        if v > fond + seuil:
            cur = (y, y) if cur is None else (cur[0], y)
        else:
            if cur and cur[1] - cur[0] > 20:
                out.append(cur)
            cur = None
    if cur and cur[1] - cur[0] > 20:
        out.append(cur)
    return fond, out


def bords_carte(im, y, seuil=8):
    g = im.convert("L")
    w, _ = im.size
    fond = sorted(g.crop((5, y, 25, y + 1)).getdata())[10]
    xs = [x for x in range(w) if g.getpixel((x, y)) > fond + seuil]
    return (xs[0], xs[-1]) if xs else None


def disque(im, x0, x1, y0, y1):
    """bbox du pixel le plus saturé-vert (pastille) dans la zone."""
    best = None
    for y in range(y0, y1):
        for x in range(x0, x1):
            r, g, b = im.getpixel((x, y))
            if g > 100 and g - r > 20 and g - b > 10:
                if best is None:
                    best = [x, y, x, y]
                else:
                    best[0] = min(best[0], x); best[1] = min(best[1], y)
                    best[2] = max(best[2], x); best[3] = max(best[3], y)
    return best


for nom, path, y0, y1, label in (
        ("MAQUETTE cadre154", MAQ, 600, 1420, "LES MAILLONS"),
        ("CAPTURE 2400", CAP, 1330, 1860, "LES MAILLONS"),
        ("CAPTURE 2400 _bas", BAS, 1330, 1860, "(défilée)")):
    im = Image.open(path).convert("RGB")
    print(f"=== {nom} : {path.split('/')[-1]} {im.size} ===")
    fond, cs = cartes(im, y0, y1)
    print(f"  fond de page (L médian, colonne x=5..25) = {fond}")
    print(f"  cartes détectées (colonne x=200) : {len(cs)}")
    for i, (a, b) in enumerate(cs):
        bx = bords_carte(im, (a + b) // 2)
        rempl = med(im, 300, a + 8, 400, a + 18)
        past = disque(im, (bx[0] if bx else 0), (bx[0] if bx else 0) + 160, a, b + 1)
        print(f"    carte {i}: y {a}..{b} (h={b-a+1})  x {bx}  "
              f"remplissage={rempl}  pastille bbox={past}"
              + (f" d={past[2]-past[0]+1}x{past[3]-past[1]+1}" if past else ""))
    if len(cs) >= 2:
        print(f"    pas vertical entre cartes = {[cs[i+1][0]-cs[i][0] for i in range(len(cs)-1)]}")
        print(f"    gouttière entre cartes = {[cs[i+1][0]-cs[i][1]-1 for i in range(len(cs)-1)]}")
    print()
