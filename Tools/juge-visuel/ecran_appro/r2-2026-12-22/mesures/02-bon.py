#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le BON DE COMMANDE : papier, coins, filets pointillés, rythme des rangées, perforation, encres.

Référence = cadre 48 (reference-1080x2102.png). Capture = E03_Chanedappro_1080x2400.png.
Échelle X = 1,000 (1080 px = 300 CSS des deux côtés, dossier.md §Échelle) ⇒ les px X et les
épaisseurs se comparent DIRECTEMENT ; en Y on compare les ÉCARTS INTERNES (pitch des rangées),
jamais les y absolus.

Contrôle positif attendu : couleur du papier identique des deux côtés.
Contrôle négatif attendu : hauteur du papier (la réf porte la bande rouge « pénurie », pas la
capture — écart de DONNÉE listé ASSUMÉ au dossier) ⇒ l'instrument doit les séparer.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

REF = R + "ecran_appro/reference-1080x2102.png"
CAP = R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png"


def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    return tuple(sorted(c[k] for c in px)[len(px) // 2] for k in range(3))


def lignes_papier(im, seuil=190, part=0.6):
    g = im.convert("L")
    w, h = im.size
    out = []
    for y in range(h):
        row = list(g.crop((0, y, w, y + 1)).getdata())
        n = sum(1 for v in row if v > seuil)
        out.append(n)
    return out


def bande(counts, w, part=0.6):
    """plus longue plage contiguë de lignes où > part de la largeur est claire."""
    best = cur = None
    for y, n in enumerate(counts):
        if n > part * w:
            cur = (y, y) if cur is None else (cur[0], y)
            if best is None or (cur[1] - cur[0]) > (best[1] - best[0]):
                best = cur
        else:
            cur = None
    return best


def bords_x(im, y, seuil=190):
    g = im.convert("L")
    w, _ = im.size
    row = [g.getpixel((x, y)) for x in range(w)]
    x0 = next(x for x in range(w) if row[x] > seuil)
    x1 = w - 1 - next(k for k in range(w) if row[w - 1 - k] > seuil)
    return x0, x1


def profil_coin(im, ytop, seuil=190, n=14):
    g = im.convert("L")
    w, _ = im.size
    out = []
    for k in range(n):
        y = ytop + k
        xs = [x for x in range(w // 2) if g.getpixel((x, y)) > seuil]
        out.append(xs[0] if xs else None)
    return out


def filets(im, x0, x1, y0, y1, seuil=25):
    g = im.convert("L")
    fond = med(im, x0 + 30, y0, x0 + 60, y0 + 4)[0]
    out = []
    for y in range(y0, y1):
        row = list(g.crop((x0, y, x1, y + 1)).getdata())
        n = sum(1 for v in row if v < fond - seuil)
        if n >= 0.08 * (x1 - x0):
            out.append((y, round(100.0 * n / (x1 - x0))))
    return out


def groupes(lignes, trou=3):
    g, cur = [], []
    for y, pc in lignes:
        if cur and y - cur[-1][0] > trou:
            g.append(cur)
            cur = []
        cur.append((y, pc))
    if cur:
        g.append(cur)
    return g


def periode_pointilles(im, y, x0, x1, seuil=25):
    """période et longueur de tiret d'un filet pointillé sur la ligne y."""
    g = im.convert("L")
    fond = med(im, x0 + 30, y - 12, x0 + 60, y - 8)[0]
    runs, cur = [], 0
    starts = []
    for x in range(x0, x1):
        d = g.getpixel((x, y)) < fond - seuil
        if d:
            if cur == 0:
                starts.append(x)
            cur += 1
        else:
            if cur:
                runs.append(cur)
            cur = 0
    if cur:
        runs.append(cur)
    per = [starts[i + 1] - starts[i] for i in range(len(starts) - 1)]
    per_med = sorted(per)[len(per) // 2] if per else None
    run_med = sorted(runs)[len(runs) // 2] if runs else None
    return len(runs), run_med, per_med


for nom, path in (("REF cadre48", REF), ("CAPTURE 2400", CAP)):
    im = Image.open(path).convert("RGB")
    w, h = im.size
    print(f"=== {nom} : {path.split('/')[-1]} {im.size} ===")
    cnt = lignes_papier(im)
    y0, y1 = bande(cnt, w)
    x0, x1 = bords_x(im, y0 + 8)
    print(f"  papier : y {y0}..{y1} (h={y1-y0+1})   x {x0}..{x1} (l={x1-x0+1})")
    print(f"  marge gauche={x0} px, marge droite={w-1-x1} px")
    print(f"  papier RGB (médiane 40x20, loin des bords) = {med(im, x0+40, y0+6, x0+80, y0+26)}")
    print(f"  coin haut-gauche : 1er x clair, lignes y0..y0+13 = {profil_coin(im, y0)}")
    print("  filets / bandes dans le papier (y début..fin, couverture max %) :")
    gs = groupes(filets(im, x0 + 20, x1 - 20, y0 + 2, y1 + 40))
    for grp in gs:
        ys = [a for a, _ in grp]
        print(f"    y {ys[0]}..{ys[-1]} (h={len(ys)}) couv_max={max(c for _, c in grp)} %")
    # filets pointillés = groupes de hauteur <= 5 et couverture 30..70 %
    pointilles = [grp[0][0] for grp in gs if len(grp) <= 5 and 30 <= max(c for _, c in grp) <= 70]
    print(f"  filets pointillés détectés à y = {pointilles}")
    if len(pointilles) >= 2:
        print(f"  pas entre filets = {[pointilles[i+1]-pointilles[i] for i in range(len(pointilles)-1)]}")
    for y in pointilles[:1]:
        n, run, per = periode_pointilles(im, y + 1, x0 + 20, x1 - 20)
        print(f"  pointillé y={y+1} : {n} tirets, tiret médian={run} px, période médiane={per} px")
        print(f"  encre du pointillé (médiane sur 1 px) = {med(im, x0+40, y+1, x1-40, y+2)}")
    print()
